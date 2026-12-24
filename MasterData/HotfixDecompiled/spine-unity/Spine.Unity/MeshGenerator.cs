namespace Spine.Unity
{
	[Serializable]
	public class MeshGenerator
	{
		[Serializable]
		public class Settings
		{
			public bool useClipping = true;

			[Range(-0.1f, 0f)]
			public float zSpacing;

			public bool tintBlack;

			[FormerlySerializedAs("canvasGroupTintBlack")]
			[Tooltip("Enable when using SkeletonGraphic under a CanvasGroup. When enabled, PMA Vertex Color alpha value is stored at uv2.g instead of color.a to capture CanvasGroup modifying color.a. Also helps to detect correct parameter setting combinations.")]
			public bool canvasGroupCompatible;

			public bool pmaVertexColors = true;

			public bool addNormals;

			public bool calculateTangents;

			public bool immutableTriangles;

			public static Settings Default => new Settings();
		}

		[NonSerialized]
		public Settings settings = Settings.Default;

		public static bool? linearColorSpaceGlobal;

		private const float BoundsMinDefault = float.PositiveInfinity;

		private const float BoundsMaxDefault = float.NegativeInfinity;

		[NonSerialized]
		protected readonly ExposedList<Vector3> vertexBuffer = new ExposedList<Vector3>(4);

		[NonSerialized]
		protected readonly ExposedList<Vector2> uvBuffer = new ExposedList<Vector2>(4);

		[NonSerialized]
		protected readonly ExposedList<Color32> colorBuffer = new ExposedList<Color32>(4);

		[NonSerialized]
		protected readonly ExposedList<ExposedList<int>> submeshes = new ExposedList<ExposedList<int>>
		{
			new ExposedList<int>(6)
		};

		[NonSerialized]
		private Vector2 meshBoundsMin;

		[NonSerialized]
		private Vector2 meshBoundsMax;

		[NonSerialized]
		private float meshBoundsThickness;

		[NonSerialized]
		private int submeshIndex;

		[NonSerialized]
		private SkeletonClipping clipper = new SkeletonClipping();

		[NonSerialized]
		private float[] tempVerts = new float[8];

		[NonSerialized]
		private int[] regionTriangles = new int[6] { 0, 1, 2, 2, 3, 0 };

		[NonSerialized]
		private Vector3[] normals;

		[NonSerialized]
		private Vector4[] tangents;

		[NonSerialized]
		private Vector2[] tempTanBuffer;

		[NonSerialized]
		private ExposedList<Vector2> uv2;

		[NonSerialized]
		private ExposedList<Vector2> uv3;

		public Vector2[] UV2
		{
			get
			{
				PrepareOptionalUVBuffer(ref uv2, vertexBuffer.Count);
				return uv2.Items;
			}
		}

		public Vector2[] UV3
		{
			get
			{
				PrepareOptionalUVBuffer(ref uv3, vertexBuffer.Count);
				return uv3.Items;
			}
		}

		public int VertexCount => vertexBuffer.Count;

		public MeshGeneratorBuffers Buffers => new MeshGeneratorBuffers
		{
			vertexCount = VertexCount,
			vertexBuffer = vertexBuffer.Items,
			uvBuffer = uvBuffer.Items,
			colorBuffer = colorBuffer.Items,
			meshGenerator = this
		};

		public SkeletonClipping SkeletonClipping => clipper;

		public int SubmeshIndexCount(int submeshIndex)
		{
			return submeshes.Items[submeshIndex].Count;
		}

		public MeshGenerator()
		{
			submeshes.TrimExcess();
		}

		public static void InitializeGlobalSettings()
		{
			if (!linearColorSpaceGlobal.HasValue)
			{
				linearColorSpaceGlobal = QualitySettings.activeColorSpace == ColorSpace.Linear;
			}
		}

		public static void GenerateSingleSubmeshInstruction(SkeletonRendererInstruction instructionOutput, Skeleton skeleton, Material material)
		{
			ExposedList<Slot> appliedPose = skeleton.DrawOrder.AppliedPose;
			int count = appliedPose.Count;
			instructionOutput.Clear();
			ExposedList<SubmeshInstruction> submeshInstructions = instructionOutput.submeshInstructions;
			instructionOutput.attachments.Resize(count);
			Attachment[] items = instructionOutput.attachments.Items;
			int num = 0;
			SubmeshInstruction submeshInstruction = new SubmeshInstruction
			{
				skeleton = skeleton,
				preActiveClippingSlotSource = -1,
				startSlot = 0,
				rawFirstVertexIndex = 0,
				material = material,
				forceSeparate = false,
				endSlot = count
			};
			object obj = null;
			bool hasActiveClipping = false;
			Slot[] items2 = appliedPose.Items;
			for (int i = 0; i < count; i++)
			{
				Slot slot = items2[i];
				if (!slot.Bone.Active || slot.AppliedPose.GetColor().a == 0f)
				{
					items[i] = null;
					continue;
				}
				if (slot.Data.BlendMode == BlendMode.Additive)
				{
					submeshInstruction.hasPMAAdditiveSlot = true;
				}
				Attachment attachment = (items[i] = slot.AppliedPose.Attachment);
				int num2;
				int num3;
				if (attachment is RegionAttachment { Sequence: var sequence })
				{
					int index = sequence.ResolveIndex(slot.AppliedPose);
					obj = sequence.GetRegion(index);
					num2 = 4;
					num3 = 6;
				}
				else if (attachment is MeshAttachment { Sequence: var sequence2 } meshAttachment)
				{
					int index2 = sequence2.ResolveIndex(slot.AppliedPose);
					obj = sequence2.GetRegion(index2);
					num2 = meshAttachment.WorldVerticesLength >> 1;
					num3 = meshAttachment.Triangles.Length;
				}
				else
				{
					if (attachment is ClippingAttachment)
					{
						submeshInstruction.hasClipping = true;
						hasActiveClipping = true;
					}
					num2 = 0;
					num3 = 0;
				}
				submeshInstruction.rawTriangleCount += num3;
				submeshInstruction.rawVertexCount += num2;
				num += num2;
			}
			if (material == null && obj != null)
			{
				submeshInstruction.material = (Material)((AtlasRegion)obj).page.rendererObject;
			}
			instructionOutput.hasActiveClipping = hasActiveClipping;
			instructionOutput.rawVertexCount = num;
			if (num > 0)
			{
				submeshInstructions.Resize(1);
				submeshInstructions.Items[0] = submeshInstruction;
			}
			else
			{
				submeshInstructions.Resize(0);
			}
		}

		public static bool RequiresMultipleSubmeshesByDrawOrder(Skeleton skeleton)
		{
			ExposedList<Slot> appliedPose = skeleton.DrawOrder.AppliedPose;
			int count = appliedPose.Count;
			Slot[] items = appliedPose.Items;
			Material material = null;
			for (int i = 0; i < count; i++)
			{
				Slot slot = items[i];
				if (!slot.Bone.Active || slot.AppliedPose.GetColor().a == 0f || !(slot.AppliedPose.Attachment is IHasSequence { Sequence: var sequence }))
				{
					continue;
				}
				int index = sequence.ResolveIndex(slot.AppliedPose);
				Material material2 = (Material)((AtlasRegion)sequence.GetRegion(index)).page.rendererObject;
				if (material != material2)
				{
					if (material != null)
					{
						return true;
					}
					material = material2;
				}
			}
			return false;
		}

		public static void GenerateSkeletonRendererInstruction(SkeletonRendererInstruction instructionOutput, Skeleton skeleton, Dictionary<Slot, Material> customSlotMaterials, List<Slot> separatorSlots, bool enableSeparation, bool immutableTriangles = false)
		{
			ExposedList<Slot> appliedPose = skeleton.DrawOrder.AppliedPose;
			int count = appliedPose.Count;
			instructionOutput.Clear();
			ExposedList<SubmeshInstruction> submeshInstructions = instructionOutput.submeshInstructions;
			instructionOutput.attachments.Resize(count);
			Attachment[] items = instructionOutput.attachments.Items;
			int num = 0;
			bool hasActiveClipping = false;
			SubmeshInstruction submeshInstruction = new SubmeshInstruction
			{
				skeleton = skeleton,
				preActiveClippingSlotSource = -1
			};
			bool flag = customSlotMaterials != null && customSlotMaterials.Count > 0;
			int num2 = separatorSlots?.Count ?? 0;
			bool flag2 = num2 > 0;
			int num3 = -1;
			int preActiveClippingSlotSource = -1;
			SlotData slotData = null;
			int num4 = 0;
			Slot[] items2 = appliedPose.Items;
			for (int i = 0; i < count; i++)
			{
				Slot slot = items2[i];
				if (!slot.Bone.Active || (slot.AppliedPose.GetColor().a == 0f && slot.Data != slotData))
				{
					items[i] = null;
					continue;
				}
				if (slot.Data.BlendMode == BlendMode.Additive)
				{
					submeshInstruction.hasPMAAdditiveSlot = true;
				}
				Attachment attachment = (items[i] = slot.AppliedPose.Attachment);
				int num5 = 0;
				int num6 = 0;
				object obj = null;
				bool flag3 = false;
				if (attachment is RegionAttachment { Sequence: var sequence })
				{
					int index = sequence.ResolveIndex(slot.AppliedPose);
					obj = sequence.GetRegion(index);
					num5 = 4;
					num6 = 6;
				}
				else if (attachment is MeshAttachment { Sequence: var sequence2 } meshAttachment)
				{
					int index2 = sequence2.ResolveIndex(slot.AppliedPose);
					obj = sequence2.GetRegion(index2);
					num5 = meshAttachment.WorldVerticesLength >> 1;
					num6 = meshAttachment.Triangles.Length;
				}
				else
				{
					if (attachment is ClippingAttachment clippingAttachment)
					{
						slotData = clippingAttachment.EndSlot;
						num3 = i;
						submeshInstruction.hasClipping = true;
						hasActiveClipping = true;
					}
					flag3 = true;
				}
				if (flag2)
				{
					submeshInstruction.forceSeparate = false;
					for (int j = 0; j < num2; j++)
					{
						if (slot == separatorSlots[j])
						{
							submeshInstruction.forceSeparate = true;
							break;
						}
					}
				}
				if (flag3)
				{
					if (submeshInstruction.forceSeparate & enableSeparation)
					{
						submeshInstruction.endSlot = i;
						submeshInstruction.preActiveClippingSlotSource = preActiveClippingSlotSource;
						submeshInstructions.Resize(num4 + 1);
						submeshInstructions.Items[num4] = submeshInstruction;
						num4++;
						submeshInstruction.startSlot = i;
						preActiveClippingSlotSource = num3;
						submeshInstruction.rawTriangleCount = 0;
						submeshInstruction.rawVertexCount = 0;
						submeshInstruction.rawFirstVertexIndex = num;
						submeshInstruction.hasClipping = num3 >= 0;
					}
				}
				else
				{
					Material value = null;
					if (flag)
					{
						if (!customSlotMaterials.TryGetValue(slot, out value) && obj != null)
						{
							value = (Material)((AtlasRegion)obj).page.rendererObject;
						}
					}
					else if (obj != null)
					{
						value = (Material)((AtlasRegion)obj).page.rendererObject;
					}
					if (submeshInstruction.forceSeparate || (submeshInstruction.rawVertexCount > 0 && (object)submeshInstruction.material != value))
					{
						submeshInstruction.endSlot = i;
						submeshInstruction.preActiveClippingSlotSource = preActiveClippingSlotSource;
						submeshInstructions.Resize(num4 + 1);
						submeshInstructions.Items[num4] = submeshInstruction;
						num4++;
						submeshInstruction.startSlot = i;
						preActiveClippingSlotSource = num3;
						submeshInstruction.rawTriangleCount = 0;
						submeshInstruction.rawVertexCount = 0;
						submeshInstruction.rawFirstVertexIndex = num;
						submeshInstruction.hasClipping = num3 >= 0;
					}
					submeshInstruction.material = value;
					submeshInstruction.rawTriangleCount += num6;
					submeshInstruction.rawVertexCount += num5;
					submeshInstruction.rawFirstVertexIndex = num;
					num += num5;
				}
				if (slotData != null && slot.Data == slotData && i != num3)
				{
					slotData = null;
					num3 = -1;
				}
			}
			if (submeshInstruction.rawVertexCount > 0)
			{
				submeshInstruction.endSlot = count;
				submeshInstruction.preActiveClippingSlotSource = preActiveClippingSlotSource;
				submeshInstruction.forceSeparate = false;
				submeshInstructions.Resize(num4 + 1);
				submeshInstructions.Items[num4] = submeshInstruction;
			}
			instructionOutput.hasActiveClipping = hasActiveClipping;
			instructionOutput.rawVertexCount = num;
			instructionOutput.immutableTriangles = immutableTriangles;
		}

		public void Begin()
		{
			vertexBuffer.Clear(clearArray: false);
			colorBuffer.Clear(clearArray: false);
			uvBuffer.Clear(clearArray: false);
			clipper.ClipEnd();
			meshBoundsMin.x = float.PositiveInfinity;
			meshBoundsMin.y = float.PositiveInfinity;
			meshBoundsMax.x = float.NegativeInfinity;
			meshBoundsMax.y = float.NegativeInfinity;
			meshBoundsThickness = 0f;
			submeshIndex = 0;
			submeshes.Count = 1;
		}

		public void AddSubmesh(SubmeshInstruction instruction, bool updateTriangles = true)
		{
			Settings settings = this.settings;
			int newSize = submeshIndex + 1;
			submeshes.EnsureSize(newSize);
			ExposedList<int> exposedList = submeshes.Items[submeshIndex];
			if (exposedList == null)
			{
				exposedList = (submeshes.Items[submeshIndex] = new ExposedList<int>());
			}
			exposedList.Clear(clearArray: false);
			Skeleton skeleton = instruction.skeleton;
			Slot[] items = skeleton.DrawOrder.AppliedPose.Items;
			Color32 color = default;
			Color color2 = skeleton.GetColor();
			Vector2 vector = meshBoundsMin;
			Vector2 vector2 = meshBoundsMax;
			float zSpacing = settings.zSpacing;
			bool pmaVertexColors = settings.pmaVertexColors;
			bool tintBlack = settings.tintBlack;
			bool flag = linearColorSpaceGlobal ?? false;
			bool flag2 = settings.useClipping && instruction.hasClipping;
			bool flag3 = settings.tintBlack && settings.canvasGroupCompatible;
			if (flag2 && instruction.preActiveClippingSlotSource >= 0)
			{
				Slot slot = items[instruction.preActiveClippingSlotSource];
				clipper.ClipStart(skeleton, slot, slot.AppliedPose.Attachment as ClippingAttachment);
			}
			for (int i = instruction.startSlot; i < instruction.endSlot; i++)
			{
				Slot slot2 = items[i];
				SlotPose appliedPose = slot2.AppliedPose;
				Color color3 = appliedPose.GetColor();
				if (!slot2.Bone.Active || color3.a == 0f)
				{
					clipper.ClipEnd(slot2);
					continue;
				}
				Attachment attachment = appliedPose.Attachment;
				float z = zSpacing * (float)i;
				float[] array = tempVerts;
				float[] array2;
				int[] array3;
				Color color4;
				int num;
				int num2;
				if (attachment is RegionAttachment { Sequence: var sequence } regionAttachment)
				{
					int index = sequence.ResolveIndex(appliedPose);
					regionAttachment.ComputeWorldVertices(slot2, sequence.GetOffsets(index), array, 0);
					array2 = sequence.GetUVs(index);
					array3 = regionTriangles;
					color4 = regionAttachment.GetColor();
					num = 4;
					num2 = 6;
				}
				else
				{
					if (!(attachment is MeshAttachment { WorldVerticesLength: var worldVerticesLength } meshAttachment))
					{
						if (flag2 && attachment is ClippingAttachment clip)
						{
							clipper.ClipStart(skeleton, slot2, clip);
						}
						else
						{
							clipper.ClipEnd(slot2);
						}
						continue;
					}
					if (array.Length < worldVerticesLength)
					{
						array = (tempVerts = new float[worldVerticesLength]);
					}
					Sequence sequence2 = meshAttachment.Sequence;
					int index2 = sequence2.ResolveIndex(appliedPose);
					meshAttachment.ComputeWorldVertices(skeleton, slot2, 0, worldVerticesLength, array, 0);
					array2 = sequence2.GetUVs(index2);
					array3 = meshAttachment.Triangles;
					color4 = meshAttachment.GetColor();
					num = worldVerticesLength >> 1;
					num2 = meshAttachment.Triangles.Length;
				}
				float a = 1f;
				Color color5 = color2 * color3 * color4;
				if (pmaVertexColors)
				{
					float num3 = color5.a;
					bool flag4 = slot2.Data.BlendMode == BlendMode.Additive;
					if (flag & flag4)
					{
						num3 = Mathf.LinearToGammaSpace(num3);
					}
					color.a = (byte)(num3 * 255f);
					color.r = (byte)(color5.r * (float)(int)color.a);
					color.g = (byte)(color5.g * (float)(int)color.a);
					color.b = (byte)(color5.b * (float)(int)color.a);
					if (flag3)
					{
						a = (flag4 ? 0f : num3);
						color.a = byte.MaxValue;
					}
					else if (flag4)
					{
						color.a = 0;
					}
				}
				else
				{
					color.a = (byte)(color5.a * 255f);
					color.r = (byte)(color5.r * 255f);
					color.g = (byte)(color5.g * 255f);
					color.b = (byte)(color5.b * 255f);
				}
				if (flag2 && clipper.IsClipping && clipper.ClipTriangles(array, array3, num2, array2))
				{
					array = clipper.ClippedVertices.Items;
					num = clipper.ClippedVertices.Count >> 1;
					array3 = clipper.ClippedTriangles.Items;
					num2 = clipper.ClippedTriangles.Count;
					array2 = clipper.ClippedUVs.Items;
				}
				if (num != 0 && num2 != 0)
				{
					if (tintBlack)
					{
						Color? darkColor = appliedPose.GetDarkColor();
						Color darkColor2 = ((!darkColor.HasValue) ? new Color(0f, 0f, 0f) : darkColor.Value);
						if (pmaVertexColors)
						{
							float num4 = color5.a;
							bool flag5 = slot2.Data.BlendMode == BlendMode.Additive;
							if (flag & flag5)
							{
								num4 = Mathf.LinearToGammaSpace(num4);
							}
							darkColor2 *= num4;
						}
						AddAttachmentTintBlack(darkColor2, a, num);
					}
					int count = vertexBuffer.Count;
					int num5 = count + num;
					int num6 = vertexBuffer.Items.Length;
					if (num5 > num6)
					{
						int num7 = (int)((float)num6 * 1.3f);
						if (num7 < num5)
						{
							num7 = num5;
						}
						Array.Resize(ref vertexBuffer.Items, num7);
						Array.Resize(ref uvBuffer.Items, num7);
						Array.Resize(ref colorBuffer.Items, num7);
					}
					vertexBuffer.Count = (uvBuffer.Count = (colorBuffer.Count = num5));
					Vector3[] items2 = vertexBuffer.Items;
					Vector2[] items3 = uvBuffer.Items;
					Color32[] items4 = colorBuffer.Items;
					if (count == 0)
					{
						for (int j = 0; j < num; j++)
						{
							int num8 = count + j;
							int num9 = j << 1;
							float num10 = array[num9];
							float num11 = array[num9 + 1];
							items2[num8] = new Vector3(num10, num11, z);
							items3[num8] = new Vector2(array2[num9], array2[num9 + 1]);
							items4[num8] = color;
							if (num10 < vector.x)
							{
								vector.x = num10;
							}
							if (num10 > vector2.x)
							{
								vector2.x = num10;
							}
							if (num11 < vector.y)
							{
								vector.y = num11;
							}
							if (num11 > vector2.y)
							{
								vector2.y = num11;
							}
						}
					}
					else
					{
						for (int k = 0; k < num; k++)
						{
							int num12 = count + k;
							int num13 = k << 1;
							float num14 = array[num13];
							float num15 = array[num13 + 1];
							items2[num12] = new Vector3(num14, num15, z);
							items3[num12] = new Vector2(array2[num13], array2[num13 + 1]);
							items4[num12] = color;
							if (num14 < vector.x)
							{
								vector.x = num14;
							}
							else if (num14 > vector2.x)
							{
								vector2.x = num14;
							}
							if (num15 < vector.y)
							{
								vector.y = num15;
							}
							else if (num15 > vector2.y)
							{
								vector2.y = num15;
							}
						}
					}
					if (updateTriangles)
					{
						int count2 = exposedList.Count;
						int num16 = count2 + num2;
						if (num16 > exposedList.Items.Length)
						{
							Array.Resize(ref exposedList.Items, num16);
						}
						exposedList.Count = num16;
						int[] items5 = exposedList.Items;
						for (int l = 0; l < num2; l++)
						{
							items5[count2 + l] = array3[l] + count;
						}
					}
				}
				clipper.ClipEnd(slot2);
			}
			clipper.ClipEnd();
			meshBoundsMin = vector;
			meshBoundsMax = vector2;
			meshBoundsThickness = (float)instruction.endSlot * zSpacing;
			int[] items6 = exposedList.Items;
			int m = exposedList.Count;
			for (int num17 = items6.Length; m < num17; m++)
			{
				items6[m] = 0;
			}
			submeshIndex++;
		}

		public void BuildMesh(SkeletonRendererInstruction instruction, bool updateTriangles)
		{
			SubmeshInstruction[] items = instruction.submeshInstructions.Items;
			int i = 0;
			for (int count = instruction.submeshInstructions.Count; i < count; i++)
			{
				AddSubmesh(items[i], updateTriangles);
			}
		}

		public void BuildMeshWithArrays(SkeletonRendererInstruction instruction, bool updateTriangles)
		{
			Settings settings = this.settings;
			bool flag = settings.tintBlack && settings.canvasGroupCompatible;
			int rawVertexCount = instruction.rawVertexCount;
			bool flag2 = linearColorSpaceGlobal ?? false;
			if (rawVertexCount > vertexBuffer.Items.Length)
			{
				Array.Resize(ref vertexBuffer.Items, rawVertexCount);
				Array.Resize(ref uvBuffer.Items, rawVertexCount);
				Array.Resize(ref colorBuffer.Items, rawVertexCount);
			}
			vertexBuffer.Count = (uvBuffer.Count = (colorBuffer.Count = rawVertexCount));
			Color32 color = default;
			int num = 0;
			float[] array = tempVerts;
			Vector2 vector = meshBoundsMin;
			Vector2 vector2 = meshBoundsMax;
			Vector3[] items = vertexBuffer.Items;
			Vector2[] items2 = uvBuffer.Items;
			Color32[] items3 = colorBuffer.Items;
			int num2 = 0;
			int i = 0;
			Vector2 vector3 = default;
			Vector2 vector4 = default;
			for (int count = instruction.submeshInstructions.Count; i < count; i++)
			{
				SubmeshInstruction submeshInstruction = instruction.submeshInstructions.Items[i];
				Skeleton skeleton = submeshInstruction.skeleton;
				Slot[] items4 = skeleton.DrawOrder.AppliedPose.Items;
				Color color2 = skeleton.GetColor();
				int endSlot = submeshInstruction.endSlot;
				int startSlot = submeshInstruction.startSlot;
				num2 = endSlot;
				if (settings.tintBlack)
				{
					int num3 = num;
					vector3.y = 1f;
					PrepareOptionalUVBuffer(ref uv2, rawVertexCount);
					PrepareOptionalUVBuffer(ref uv3, rawVertexCount);
					Vector2[] items5 = uv2.Items;
					Vector2[] items6 = uv3.Items;
					for (int j = startSlot; j < endSlot; j++)
					{
						Slot slot = items4[j];
						SlotPose appliedPose = slot.AppliedPose;
						Color color3 = appliedPose.GetColor();
						if (!slot.Bone.Active || color3.a == 0f)
						{
							continue;
						}
						Attachment attachment = appliedPose.Attachment;
						Color? darkColor = appliedPose.GetDarkColor();
						Color color4 = ((!darkColor.HasValue) ? new Color(0f, 0f, 0f) : darkColor.Value);
						vector4.x = color4.r;
						vector4.y = color4.g;
						vector3.x = color4.b;
						vector3.y = 1f;
						if (attachment is RegionAttachment regionAttachment)
						{
							Color color5 = regionAttachment.GetColor();
							if (settings.pmaVertexColors)
							{
								float num4 = color2.a * color3.a * color5.a;
								bool flag3 = slot.Data.BlendMode == BlendMode.Additive;
								if (flag2 & flag3)
								{
									num4 = Mathf.LinearToGammaSpace(num4);
								}
								vector4.x *= num4;
								vector4.y *= num4;
								vector3.x *= num4;
								vector3.y = (flag3 ? 0f : num4);
							}
							items5[num3] = vector4;
							items5[num3 + 1] = vector4;
							items5[num3 + 2] = vector4;
							items5[num3 + 3] = vector4;
							items6[num3] = vector3;
							items6[num3 + 1] = vector3;
							items6[num3 + 2] = vector3;
							items6[num3 + 3] = vector3;
							num3 += 4;
						}
						else
						{
							if (!(attachment is MeshAttachment meshAttachment))
							{
								continue;
							}
							Color color6 = meshAttachment.GetColor();
							if (settings.pmaVertexColors)
							{
								float num5 = color2.a * color3.a * color6.a;
								bool flag4 = slot.Data.BlendMode == BlendMode.Additive;
								if (flag2 & flag4)
								{
									num5 = Mathf.LinearToGammaSpace(num5);
								}
								vector4.x *= num5;
								vector4.y *= num5;
								vector3.x *= num5;
								vector3.y = (flag4 ? 0f : num5);
							}
							int worldVerticesLength = meshAttachment.WorldVerticesLength;
							for (int k = 0; k < worldVerticesLength; k += 2)
							{
								items5[num3] = vector4;
								items6[num3] = vector3;
								num3++;
							}
						}
					}
				}
				for (int l = startSlot; l < endSlot; l++)
				{
					Slot slot2 = items4[l];
					SlotPose appliedPose2 = slot2.AppliedPose;
					Color color7 = appliedPose2.GetColor();
					if (!slot2.Bone.Active || color7.a == 0f)
					{
						continue;
					}
					Attachment attachment2 = slot2.AppliedPose.Attachment;
					float z = (float)l * settings.zSpacing;
					if (attachment2 is RegionAttachment { Sequence: var sequence } regionAttachment2)
					{
						int index = sequence.ResolveIndex(appliedPose2);
						regionAttachment2.ComputeWorldVertices(slot2, sequence.GetOffsets(index), array, 0);
						Color color8 = regionAttachment2.GetColor();
						Color color9 = color2 * color7 * color8;
						float num6 = array[0];
						float num7 = array[1];
						float num8 = array[2];
						float num9 = array[3];
						float num10 = array[4];
						float num11 = array[5];
						float num12 = array[6];
						float num13 = array[7];
						items[num] = new Vector3(num6, num7, z);
						items[num + 1] = new Vector3(num12, num13, z);
						items[num + 2] = new Vector3(num8, num9, z);
						items[num + 3] = new Vector3(num10, num11, z);
						if (settings.pmaVertexColors)
						{
							float num14 = color9.a;
							bool flag5 = slot2.Data.BlendMode == BlendMode.Additive;
							if (flag2 & flag5)
							{
								num14 = Mathf.LinearToGammaSpace(num14);
							}
							color.a = (byte)(num14 * 255f);
							color.r = (byte)(color9.r * (float)(int)color.a);
							color.g = (byte)(color9.g * (float)(int)color.a);
							color.b = (byte)(color9.b * (float)(int)color.a);
							if (flag)
							{
								color.a = byte.MaxValue;
							}
							else if (flag5)
							{
								color.a = 0;
							}
						}
						else
						{
							color.a = (byte)(color9.a * 255f);
							color.r = (byte)(color9.r * 255f);
							color.g = (byte)(color9.g * 255f);
							color.b = (byte)(color9.b * 255f);
						}
						items3[num] = color;
						items3[num + 1] = color;
						items3[num + 2] = color;
						items3[num + 3] = color;
						float[] uVs = sequence.GetUVs(index);
						items2[num] = new Vector2(uVs[0], uVs[1]);
						items2[num + 1] = new Vector2(uVs[6], uVs[7]);
						items2[num + 2] = new Vector2(uVs[2], uVs[3]);
						items2[num + 3] = new Vector2(uVs[4], uVs[5]);
						if (num6 < vector.x)
						{
							vector.x = num6;
						}
						if (num6 > vector2.x)
						{
							vector2.x = num6;
						}
						if (num8 < vector.x)
						{
							vector.x = num8;
						}
						else if (num8 > vector2.x)
						{
							vector2.x = num8;
						}
						if (num10 < vector.x)
						{
							vector.x = num10;
						}
						else if (num10 > vector2.x)
						{
							vector2.x = num10;
						}
						if (num12 < vector.x)
						{
							vector.x = num12;
						}
						else if (num12 > vector2.x)
						{
							vector2.x = num12;
						}
						if (num7 < vector.y)
						{
							vector.y = num7;
						}
						if (num7 > vector2.y)
						{
							vector2.y = num7;
						}
						if (num9 < vector.y)
						{
							vector.y = num9;
						}
						else if (num9 > vector2.y)
						{
							vector2.y = num9;
						}
						if (num11 < vector.y)
						{
							vector.y = num11;
						}
						else if (num11 > vector2.y)
						{
							vector2.y = num11;
						}
						if (num13 < vector.y)
						{
							vector.y = num13;
						}
						else if (num13 > vector2.y)
						{
							vector2.y = num13;
						}
						num += 4;
					}
					else
					{
						if (!(attachment2 is MeshAttachment { WorldVerticesLength: var worldVerticesLength2 } meshAttachment2))
						{
							continue;
						}
						if (array.Length < worldVerticesLength2)
						{
							array = (tempVerts = new float[worldVerticesLength2]);
						}
						meshAttachment2.ComputeWorldVertices(skeleton, slot2, array);
						Color color10 = meshAttachment2.GetColor();
						Color color11 = color2 * color7 * color10;
						if (settings.pmaVertexColors)
						{
							float num15 = color11.a;
							bool flag6 = slot2.Data.BlendMode == BlendMode.Additive;
							if (flag2 & flag6)
							{
								num15 = Mathf.LinearToGammaSpace(num15);
							}
							color.a = (byte)(num15 * 255f);
							color.r = (byte)(color11.r * (float)(int)color.a);
							color.g = (byte)(color11.g * (float)(int)color.a);
							color.b = (byte)(color11.b * (float)(int)color.a);
							if (flag)
							{
								color.a = byte.MaxValue;
							}
							else if (flag6)
							{
								color.a = 0;
							}
						}
						else
						{
							color.a = (byte)(color11.a * 255f);
							color.r = (byte)(color11.r * 255f);
							color.g = (byte)(color11.g * 255f);
							color.b = (byte)(color11.b * 255f);
						}
						Sequence sequence2 = meshAttachment2.Sequence;
						int index2 = sequence2.ResolveIndex(appliedPose2);
						float[] uVs2 = sequence2.GetUVs(index2);
						if (num == 0)
						{
							float num16 = array[0];
							float num17 = array[1];
							if (num16 < vector.x)
							{
								vector.x = num16;
							}
							if (num16 > vector2.x)
							{
								vector2.x = num16;
							}
							if (num17 < vector.y)
							{
								vector.y = num17;
							}
							if (num17 > vector2.y)
							{
								vector2.y = num17;
							}
						}
						for (int m = 0; m < worldVerticesLength2; m += 2)
						{
							float num18 = array[m];
							float num19 = array[m + 1];
							items[num] = new Vector3(num18, num19, z);
							items3[num] = color;
							items2[num] = new Vector2(uVs2[m], uVs2[m + 1]);
							if (num18 < vector.x)
							{
								vector.x = num18;
							}
							else if (num18 > vector2.x)
							{
								vector2.x = num18;
							}
							if (num19 < vector.y)
							{
								vector.y = num19;
							}
							else if (num19 > vector2.y)
							{
								vector2.y = num19;
							}
							num++;
						}
					}
				}
			}
			meshBoundsMin = vector;
			meshBoundsMax = vector2;
			meshBoundsThickness = (float)num2 * settings.zSpacing;
			int count2 = instruction.submeshInstructions.Count;
			submeshes.Count = count2;
			if (!updateTriangles)
			{
				return;
			}
			if (submeshes.Items.Length < count2)
			{
				submeshes.EnsureSize(count2);
				int n = 0;
				for (int num20 = count2; n < num20; n++)
				{
					ExposedList<int> exposedList = submeshes.Items[n];
					if (exposedList == null)
					{
						submeshes.Items[n] = new ExposedList<int>();
					}
					else
					{
						exposedList.Clear(clearArray: false);
					}
				}
			}
			SubmeshInstruction[] items7 = instruction.submeshInstructions.Items;
			int num21 = 0;
			for (int num22 = 0; num22 < count2; num22++)
			{
				SubmeshInstruction submeshInstruction2 = items7[num22];
				ExposedList<int> exposedList2 = submeshes.Items[num22];
				int rawTriangleCount = submeshInstruction2.rawTriangleCount;
				if (rawTriangleCount > exposedList2.Items.Length)
				{
					Array.Resize(ref exposedList2.Items, rawTriangleCount);
				}
				else if (rawTriangleCount < exposedList2.Items.Length)
				{
					int[] items8 = exposedList2.Items;
					int num23 = rawTriangleCount;
					for (int num24 = items8.Length; num23 < num24; num23++)
					{
						items8[num23] = 0;
					}
				}
				exposedList2.Count = rawTriangleCount;
				int[] items9 = exposedList2.Items;
				int num25 = 0;
				Slot[] items10 = submeshInstruction2.skeleton.DrawOrder.AppliedPose.Items;
				int num26 = submeshInstruction2.startSlot;
				for (int endSlot2 = submeshInstruction2.endSlot; num26 < endSlot2; num26++)
				{
					Slot slot3 = items10[num26];
					if (!slot3.Bone.Active || slot3.AppliedPose.GetColor().a == 0f)
					{
						continue;
					}
					Attachment attachment3 = items10[num26].AppliedPose.Attachment;
					if (attachment3 is RegionAttachment)
					{
						items9[num25] = num21;
						items9[num25 + 1] = num21 + 2;
						items9[num25 + 2] = num21 + 1;
						items9[num25 + 3] = num21 + 2;
						items9[num25 + 4] = num21 + 3;
						items9[num25 + 5] = num21 + 1;
						num25 += 6;
						num21 += 4;
					}
					else if (attachment3 is MeshAttachment { Triangles: var triangles } meshAttachment3)
					{
						int num27 = 0;
						int num28 = triangles.Length;
						while (num27 < num28)
						{
							items9[num25] = num21 + triangles[num27];
							num27++;
							num25++;
						}
						num21 += meshAttachment3.WorldVerticesLength >> 1;
					}
				}
			}
		}

		public void ScaleVertexData(float scale)
		{
			Vector3[] items = vertexBuffer.Items;
			int i = 0;
			for (int count = vertexBuffer.Count; i < count; i++)
			{
				items[i] *= scale;
			}
			meshBoundsMin *= scale;
			meshBoundsMax *= scale;
			meshBoundsThickness *= scale;
		}

		public void ScaleAndOffsetVertexData(float scale, Vector2 offset2D)
		{
			Vector3 vector = new Vector3(offset2D.x, offset2D.y);
			Vector3[] items = vertexBuffer.Items;
			int i = 0;
			for (int count = vertexBuffer.Count; i < count; i++)
			{
				items[i] = items[i] * scale + vector;
			}
			meshBoundsMin *= scale;
			meshBoundsMax *= scale;
			meshBoundsMin += offset2D;
			meshBoundsMax += offset2D;
			meshBoundsThickness *= scale;
		}

		public Bounds GetMeshBounds()
		{
			if (float.IsInfinity(meshBoundsMin.x))
			{
				return default;
			}
			float num = (meshBoundsMax.x - meshBoundsMin.x) * 0.5f;
			float num2 = (meshBoundsMax.y - meshBoundsMin.y) * 0.5f;
			return new Bounds
			{
				center = new Vector3(meshBoundsMin.x + num, meshBoundsMin.y + num2),
				extents = new Vector3(num, num2, meshBoundsThickness * 0.5f)
			};
		}

		private void AddAttachmentTintBlack(Color darkColor, float a, int vertexCount)
		{
			Vector2 vector = new Vector2(darkColor.r, darkColor.g);
			Vector2 vector2 = new Vector2(darkColor.b, a);
			int count = vertexBuffer.Count;
			int vertexCount2 = count + vertexCount;
			PrepareOptionalUVBuffer(ref uv2, vertexCount2);
			PrepareOptionalUVBuffer(ref uv3, vertexCount2);
			Vector2[] items = uv2.Items;
			Vector2[] items2 = uv3.Items;
			for (int i = 0; i < vertexCount; i++)
			{
				items[count + i] = vector;
				items2[count + i] = vector2;
			}
		}

		private void PrepareOptionalUVBuffer(ref ExposedList<Vector2> uvBuffer, int vertexCount)
		{
			if (uvBuffer == null)
			{
				uvBuffer = new ExposedList<Vector2>();
			}
			if (vertexCount > uvBuffer.Items.Length)
			{
				Array.Resize(ref uvBuffer.Items, vertexCount);
			}
			uvBuffer.Count = vertexCount;
		}

		private void ResizeOptionalUVBuffer(ref ExposedList<Vector2> uvBuffer, int vertexCount)
		{
			if (uvBuffer != null && vertexCount != uvBuffer.Items.Length)
			{
				Array.Resize(ref uvBuffer.Items, vertexCount);
				uvBuffer.Count = vertexCount;
			}
		}

		public void FlipBackfaceWindingOrder()
		{
			int count = submeshes.Count;
			ExposedList<int>[] items = submeshes.Items;
			Vector3[] items2 = vertexBuffer.Items;
			for (int i = 0; i < count; i++)
			{
				ExposedList<int> obj = items[i];
				int count2 = obj.Count;
				int[] items3 = obj.Items;
				for (int j = 0; j < count2; j += 3)
				{
					int num = items3[j];
					int num2 = items3[j + 1];
					int num3 = items3[j + 2];
					Vector3 vector = items2[num];
					Vector3 vector2 = items2[num2];
					Vector3 vector3 = items2[num3];
					Vector2 vector4 = new Vector2(vector2.x - vector.x, vector2.y - vector.y);
					Vector2 vector5 = new Vector2(vector3.x - vector2.x, vector3.y - vector2.y);
					if (vector4.x * vector5.y - vector4.y * vector5.x < 0f)
					{
						items3[j + 1] = num3;
						items3[j + 2] = num2;
					}
				}
			}
		}

		public void FillVertexData(Mesh mesh)
		{
			Vector3[] items = vertexBuffer.Items;
			Vector2[] items2 = uvBuffer.Items;
			Color32[] items3 = colorBuffer.Items;
			int num = items.Length;
			int count = vertexBuffer.Count;
			Vector3 vector = ((count == 0) ? Vector3.zero : items[count - 1]);
			for (int i = count; i < num; i++)
			{
				items[i] = vector;
			}
			mesh.vertices = items;
			mesh.uv = items2;
			mesh.colors32 = items3;
			mesh.bounds = GetMeshBounds();
			if (settings.addNormals)
			{
				int num2 = 0;
				if (normals == null)
				{
					normals = new Vector3[num];
				}
				else
				{
					num2 = normals.Length;
				}
				if (num2 != num)
				{
					Array.Resize(ref normals, num);
					Vector3[] array = normals;
					for (int j = num2; j < num; j++)
					{
						array[j] = Vector3.back;
					}
				}
				mesh.normals = normals;
			}
			ResizeOptionalUVBuffer(ref uv2, num);
			ResizeOptionalUVBuffer(ref uv3, num);
			mesh.uv2 = ((uv2 == null) ? null : uv2.Items);
			mesh.uv3 = ((uv3 == null) ? null : uv3.Items);
		}

		public void FillLateVertexData(Mesh mesh)
		{
			if (settings.calculateTangents)
			{
				int count = vertexBuffer.Count;
				ExposedList<int>[] items = submeshes.Items;
				int count2 = submeshes.Count;
				Vector3[] items2 = vertexBuffer.Items;
				Vector2[] items3 = uvBuffer.Items;
				SolveTangents2DEnsureSize(ref tangents, ref tempTanBuffer, count, items2.Length);
				for (int i = 0; i < count2; i++)
				{
					int[] items4 = items[i].Items;
					int count3 = items[i].Count;
					SolveTangents2DTriangles(tempTanBuffer, items4, count3, items2, items3, count);
				}
				SolveTangents2DBuffer(tangents, tempTanBuffer, count);
				mesh.tangents = tangents;
			}
		}

		public void FillTriangles(Mesh mesh)
		{
			int count = submeshes.Count;
			ExposedList<int>[] items = submeshes.Items;
			mesh.subMeshCount = count;
			for (int i = 0; i < count; i++)
			{
				mesh.SetTriangles(items[i].Items, 0, items[i].Count, i, calculateBounds: false);
			}
		}

		public void EnsureVertexCapacity(int minimumVertexCount, bool includeTintBlack = false, bool includeTangents = false, bool includeNormals = false)
		{
			if (minimumVertexCount <= vertexBuffer.Items.Length)
			{
				return;
			}
			Array.Resize(ref vertexBuffer.Items, minimumVertexCount);
			Array.Resize(ref uvBuffer.Items, minimumVertexCount);
			Array.Resize(ref colorBuffer.Items, minimumVertexCount);
			if (includeTintBlack)
			{
				if (uv2 == null)
				{
					uv2 = new ExposedList<Vector2>(minimumVertexCount);
					uv3 = new ExposedList<Vector2>(minimumVertexCount);
				}
				uv2.EnsureSize(minimumVertexCount);
				uv3.EnsureSize(minimumVertexCount);
			}
			if (includeNormals)
			{
				if (normals == null)
				{
					normals = new Vector3[minimumVertexCount];
				}
				else
				{
					Array.Resize(ref normals, minimumVertexCount);
				}
			}
			if (includeTangents)
			{
				if (tangents == null)
				{
					tangents = new Vector4[minimumVertexCount];
				}
				else
				{
					Array.Resize(ref tangents, minimumVertexCount);
				}
			}
		}

		public void TrimExcess()
		{
			vertexBuffer.TrimExcess();
			uvBuffer.TrimExcess();
			colorBuffer.TrimExcess();
			if (uv2 != null)
			{
				uv2.TrimExcess();
			}
			if (uv3 != null)
			{
				uv3.TrimExcess();
			}
			int newSize = vertexBuffer.Items.Length;
			if (normals != null)
			{
				Array.Resize(ref normals, newSize);
			}
			if (tangents != null)
			{
				Array.Resize(ref tangents, newSize);
			}
		}

		internal static void SolveTangents2DEnsureSize(ref Vector4[] tangentBuffer, ref Vector2[] tempTanBuffer, int vertexCount, int vertexBufferLength)
		{
			if (tangentBuffer == null || tangentBuffer.Length != vertexBufferLength)
			{
				tangentBuffer = new Vector4[vertexBufferLength];
			}
			if (tempTanBuffer == null || tempTanBuffer.Length < vertexCount * 2)
			{
				tempTanBuffer = new Vector2[vertexCount * 2];
			}
		}

		internal static void SolveTangents2DTriangles(Vector2[] tempTanBuffer, int[] triangles, int triangleCount, Vector3[] vertices, Vector2[] uvs, int vertexCount)
		{
			Vector2 vector7 = default;
			Vector2 vector8 = default;
			for (int i = 0; i < triangleCount; i += 3)
			{
				int num = triangles[i];
				int num2 = triangles[i + 1];
				int num3 = triangles[i + 2];
				Vector3 vector = vertices[num];
				Vector3 vector2 = vertices[num2];
				Vector3 vector3 = vertices[num3];
				Vector2 vector4 = uvs[num];
				Vector2 vector5 = uvs[num2];
				Vector2 vector6 = uvs[num3];
				float num4 = vector2.x - vector.x;
				float num5 = vector3.x - vector.x;
				float num6 = vector2.y - vector.y;
				float num7 = vector3.y - vector.y;
				float num8 = vector5.x - vector4.x;
				float num9 = vector6.x - vector4.x;
				float num10 = vector5.y - vector4.y;
				float num11 = vector6.y - vector4.y;
				float num12 = num8 * num11 - num9 * num10;
				float num13 = ((num12 == 0f) ? 0f : (1f / num12));
				vector7.x = (num11 * num4 - num10 * num5) * num13;
				vector7.y = (num11 * num6 - num10 * num7) * num13;
				tempTanBuffer[num] = (tempTanBuffer[num2] = (tempTanBuffer[num3] = vector7));
				vector8.x = (num8 * num5 - num9 * num4) * num13;
				vector8.y = (num8 * num7 - num9 * num6) * num13;
				tempTanBuffer[vertexCount + num] = (tempTanBuffer[vertexCount + num2] = (tempTanBuffer[vertexCount + num3] = vector8));
			}
		}

		internal static void SolveTangents2DBuffer(Vector4[] tangents, Vector2[] tempTanBuffer, int vertexCount)
		{
			Vector4 vector = default;
			vector.z = 0f;
			for (int i = 0; i < vertexCount; i++)
			{
				Vector2 vector2 = tempTanBuffer[i];
				float num = Mathf.Sqrt(vector2.x * vector2.x + vector2.y * vector2.y);
				if ((double)num > 1E-05)
				{
					float num2 = 1f / num;
					vector2.x *= num2;
					vector2.y *= num2;
				}
				Vector2 vector3 = tempTanBuffer[vertexCount + i];
				vector.x = vector2.x;
				vector.y = vector2.y;
				vector.w = ((vector2.y * vector3.x > vector2.x * vector3.y) ? 1 : (-1));
				tangents[i] = vector;
			}
		}
	}
}
