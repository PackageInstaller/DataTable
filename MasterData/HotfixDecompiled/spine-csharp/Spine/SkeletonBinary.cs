namespace Spine
{
	public class SkeletonBinary : SkeletonLoader
	{
		internal class Vertices
		{
			public int length;

			public int[] bones;

			public float[] vertices;
		}

		internal class SkeletonInput
		{
			private byte[] chars = new byte[32];

			private byte[] bytesBigEndian = new byte[8];

			internal string[] strings;

			private Stream input;

			public SkeletonInput(Stream input)
			{
				this.input = input;
			}

			public int Read()
			{
				return input.ReadByte();
			}

			public byte ReadUByte()
			{
				return (byte)input.ReadByte();
			}

			public sbyte ReadSByte()
			{
				int num = input.ReadByte();
				if (num == -1)
				{
					throw new EndOfStreamException();
				}
				return (sbyte)num;
			}

			public bool ReadBoolean()
			{
				return input.ReadByte() != 0;
			}

			public float ReadFloat()
			{
				input.Read(bytesBigEndian, 0, 4);
				chars[3] = bytesBigEndian[0];
				chars[2] = bytesBigEndian[1];
				chars[1] = bytesBigEndian[2];
				chars[0] = bytesBigEndian[3];
				return BitConverter.ToSingle(chars, 0);
			}

			public int ReadInt()
			{
				input.Read(bytesBigEndian, 0, 4);
				return (bytesBigEndian[0] << 24) + (bytesBigEndian[1] << 16) + (bytesBigEndian[2] << 8) + bytesBigEndian[3];
			}

			public long ReadLong()
			{
				input.Read(bytesBigEndian, 0, 8);
				return (long)(((ulong)bytesBigEndian[0] << 56) + ((ulong)bytesBigEndian[1] << 48) + ((ulong)bytesBigEndian[2] << 40) + ((ulong)bytesBigEndian[3] << 32) + ((ulong)bytesBigEndian[4] << 24) + ((ulong)bytesBigEndian[5] << 16) + ((ulong)bytesBigEndian[6] << 8) + bytesBigEndian[7]);
			}

			public int ReadInt(bool optimizePositive)
			{
				int num = input.ReadByte();
				int num2 = num & 0x7F;
				if ((num & 0x80) != 0)
				{
					num = input.ReadByte();
					num2 |= (num & 0x7F) << 7;
					if ((num & 0x80) != 0)
					{
						num = input.ReadByte();
						num2 |= (num & 0x7F) << 14;
						if ((num & 0x80) != 0)
						{
							num = input.ReadByte();
							num2 |= (num & 0x7F) << 21;
							if ((num & 0x80) != 0)
							{
								num2 |= (input.ReadByte() & 0x7F) << 28;
							}
						}
					}
				}
				if (!optimizePositive)
				{
					return (num2 >>> 1) ^ -(num2 & 1);
				}
				return num2;
			}

			public string ReadString()
			{
				int num = ReadInt(optimizePositive: true);
				switch (num)
				{
				case 0:
					return null;
				case 1:
					return "";
				default:
				{
					num--;
					byte[] array = chars;
					if (array.Length < num)
					{
						array = new byte[num];
					}
					ReadFully(array, 0, num);
					return Encoding.UTF8.GetString(array, 0, num);
				}
				}
			}

			public string ReadStringRef()
			{
				int num = ReadInt(optimizePositive: true);
				if (num != 0)
				{
					return strings[num - 1];
				}
				return null;
			}

			public void ReadFully(byte[] buffer, int offset, int length)
			{
				while (length > 0)
				{
					int num = input.Read(buffer, offset, length);
					if (num <= 0)
					{
						throw new EndOfStreamException();
					}
					offset += num;
					length -= num;
				}
			}

			public string GetVersionString()
			{
				try
				{
					long position = input.Position;
					ReadLong();
					long position2 = input.Position;
					int num = ReadInt(optimizePositive: true);
					input.Position = position2;
					if (num <= 13)
					{
						string text = ReadString();
						if (char.IsDigit(text[0]))
						{
							return text;
						}
					}
					input.Position = position;
					return GetVersionStringOld3X();
				}
				catch (Exception ex)
				{
					throw new ArgumentException("Stream does not contain valid binary Skeleton Data.\n" + ex, "input");
				}
			}

			public string GetVersionStringOld3X()
			{
				int num = ReadInt(optimizePositive: true);
				if (num > 1)
				{
					input.Position += num - 1;
				}
				num = ReadInt(optimizePositive: true);
				if (num > 1 && num <= 13)
				{
					num--;
					byte[] array = new byte[num];
					ReadFully(array, 0, num);
					return Encoding.UTF8.GetString(array, 0, num);
				}
				throw new ArgumentException("Stream does not contain valid binary Skeleton Data.");
			}
		}

		private class LinkedMesh
		{
			internal string source;

			internal int skinIndex;

			internal int slotIndex;

			internal int sourceIndex;

			internal MeshAttachment mesh;

			internal bool inheritTimelines;

			public LinkedMesh(MeshAttachment mesh, int skinIndex, int slotIndex, int sourceIndex, string source, bool inheritTimelines)
			{
				this.mesh = mesh;
				this.skinIndex = skinIndex;
				this.slotIndex = slotIndex;
				this.sourceIndex = sourceIndex;
				this.source = source;
				this.inheritTimelines = inheritTimelines;
			}
		}

		public const int BONE_ROTATE = 0;

		public const int BONE_TRANSLATE = 1;

		public const int BONE_TRANSLATEX = 2;

		public const int BONE_TRANSLATEY = 3;

		public const int BONE_SCALE = 4;

		public const int BONE_SCALEX = 5;

		public const int BONE_SCALEY = 6;

		public const int BONE_SHEAR = 7;

		public const int BONE_SHEARX = 8;

		public const int BONE_SHEARY = 9;

		public const int BONE_INHERIT = 10;

		public const int SLOT_ATTACHMENT = 0;

		public const int SLOT_RGBA = 1;

		public const int SLOT_RGB = 2;

		public const int SLOT_RGBA2 = 3;

		public const int SLOT_RGB2 = 4;

		public const int SLOT_ALPHA = 5;

		public const int CONSTRAINT_IK = 0;

		public const int CONSTRAINT_PATH = 1;

		public const int CONSTRAINT_TRANSFORM = 2;

		public const int CONSTRAINT_PHYSICS = 3;

		public const int CONSTRAINT_SLIDER = 4;

		public const int ATTACHMENT_DEFORM = 0;

		public const int ATTACHMENT_SEQUENCE = 1;

		public const int PATH_POSITION = 0;

		public const int PATH_SPACING = 1;

		public const int PATH_MIX = 2;

		public const int PHYSICS_INERTIA = 0;

		public const int PHYSICS_STRENGTH = 1;

		public const int PHYSICS_DAMPING = 2;

		public const int PHYSICS_MASS = 4;

		public const int PHYSICS_WIND = 5;

		public const int PHYSICS_GRAVITY = 6;

		public const int PHYSICS_MIX = 7;

		public const int PHYSICS_RESET = 8;

		public const int SLIDER_TIME = 0;

		public const int SLIDER_MIX = 1;

		public const int CURVE_LINEAR = 0;

		public const int CURVE_STEPPED = 1;

		public const int CURVE_BEZIER = 2;

		private readonly List<LinkedMesh> linkedMeshes = new List<LinkedMesh>();

		public SkeletonBinary(AttachmentLoader attachmentLoader)
			: base(attachmentLoader)
		{
		}

		public SkeletonBinary(params Atlas[] atlasArray)
			: base(atlasArray)
		{
		}

		public override SkeletonData ReadSkeletonData(string path)
		{
			using FileStream file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
			try
			{
				SkeletonData skeletonData = ReadSkeletonData(file);
				skeletonData.name = Path.GetFileNameWithoutExtension(path);
				return skeletonData;
			}
			catch (Exception innerException)
			{
				throw new SerializationException("Error reading binary skeleton file: " + path, innerException);
			}
		}

		public static string GetVersionString(Stream file)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			return new SkeletonInput(file).GetVersionString();
		}

		public SkeletonData ReadSkeletonData(Stream file)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			float num = scale;
			SkeletonInput skeletonInput = new SkeletonInput(file);
			SkeletonData skeletonData = new SkeletonData();
			string text = null;
			try
			{
				long num2 = skeletonInput.ReadLong();
				skeletonData.hash = ((num2 == 0L) ? null : num2.ToString());
				skeletonData.version = skeletonInput.ReadString();
				text = skeletonData.version;
				if (string.IsNullOrEmpty(skeletonData.version))
				{
					skeletonData.version = null;
				}
				if (skeletonData.version.Length > 13)
				{
					return null;
				}
				skeletonData.x = skeletonInput.ReadFloat();
				skeletonData.y = skeletonInput.ReadFloat();
				skeletonData.width = skeletonInput.ReadFloat();
				skeletonData.height = skeletonInput.ReadFloat();
				skeletonData.referenceScale = skeletonInput.ReadFloat() * num;
				bool flag = skeletonInput.ReadBoolean();
				if (flag)
				{
					skeletonData.fps = skeletonInput.ReadFloat();
					skeletonData.imagesPath = skeletonInput.ReadString();
					if (string.IsNullOrEmpty(skeletonData.imagesPath))
					{
						skeletonData.imagesPath = null;
					}
					skeletonData.audioPath = skeletonInput.ReadString();
					if (string.IsNullOrEmpty(skeletonData.audioPath))
					{
						skeletonData.audioPath = null;
					}
				}
				int num3;
				object[] array = (skeletonInput.strings = new string[num3 = skeletonInput.ReadInt(optimizePositive: true)]);
				for (int i = 0; i < num3; i++)
				{
					array[i] = skeletonInput.ReadString();
				}
				BoneData[] items = skeletonData.bones.EnsureSize(num3 = skeletonInput.ReadInt(optimizePositive: true)).Items;
				for (int j = 0; j < num3; j++)
				{
					string name = skeletonInput.ReadString();
					BoneData parent = ((j == 0) ? null : items[skeletonInput.ReadInt(optimizePositive: true)]);
					BoneData boneData = new BoneData(j, name, parent);
					BonePose setupPose = boneData.setupPose;
					setupPose.rotation = skeletonInput.ReadFloat();
					setupPose.x = skeletonInput.ReadFloat() * num;
					setupPose.y = skeletonInput.ReadFloat() * num;
					setupPose.scaleX = skeletonInput.ReadFloat();
					setupPose.scaleY = skeletonInput.ReadFloat();
					setupPose.shearX = skeletonInput.ReadFloat();
					setupPose.shearY = skeletonInput.ReadFloat();
					setupPose.inherit = InheritEnum.Values[skeletonInput.ReadSByte()];
					boneData.Length = skeletonInput.ReadFloat() * num;
					boneData.skinRequired = skeletonInput.ReadBoolean();
					if (flag)
					{
						skeletonInput.ReadInt();
						skeletonInput.ReadString();
						skeletonInput.ReadFloat();
						skeletonInput.ReadFloat();
						skeletonInput.ReadBoolean();
					}
					items[j] = boneData;
				}
				SlotData[] items2 = skeletonData.slots.EnsureSize(num3 = skeletonInput.ReadInt(optimizePositive: true)).Items;
				for (int k = 0; k < num3; k++)
				{
					string name2 = skeletonInput.ReadString();
					BoneData boneData2 = items[skeletonInput.ReadInt(optimizePositive: true)];
					SlotData slotData = new SlotData(k, name2, boneData2);
					slotData.setupPose.SetColor(((uint)skeletonInput.ReadInt()).RGBA8888ToColor());
					int num4 = skeletonInput.ReadInt();
					if (num4 != -1)
					{
						slotData.setupPose.SetDarkColor(((uint)num4).XRGB888ToColor());
					}
					slotData.attachmentName = skeletonInput.ReadStringRef();
					slotData.blendMode = (BlendMode)skeletonInput.ReadInt(optimizePositive: true);
					if (flag)
					{
						skeletonInput.ReadBoolean();
					}
					items2[k] = slotData;
				}
				int num5 = skeletonInput.ReadInt(optimizePositive: true);
				IConstraintData[] items3 = skeletonData.constraints.EnsureSize(num5).Items;
				for (int l = 0; l < num5; l++)
				{
					string name3 = skeletonInput.ReadString();
					switch (skeletonInput.ReadUByte())
					{
					case 0:
					{
						IkConstraintData ikConstraintData = new IkConstraintData(name3);
						int num9;
						BoneData[] items5 = ikConstraintData.bones.EnsureSize(num9 = skeletonInput.ReadInt(optimizePositive: true)).Items;
						for (int n = 0; n < num9; n++)
						{
							items5[n] = items[skeletonInput.ReadInt(optimizePositive: true)];
						}
						ikConstraintData.target = items[skeletonInput.ReadInt(optimizePositive: true)];
						int num11 = skeletonInput.Read();
						ikConstraintData.skinRequired = (num11 & 1) != 0;
						if ((num11 & 2) != 0)
						{
							ikConstraintData.scaleY = (ScaleYMode)skeletonInput.Read();
						}
						IkConstraintPose setupPose3 = ikConstraintData.setupPose;
						setupPose3.bendDirection = (((num11 & 4) == 0) ? 1 : (-1));
						setupPose3.compress = (num11 & 8) != 0;
						setupPose3.stretch = (num11 & 0x10) != 0;
						if ((num11 & 0x20) != 0)
						{
							setupPose3.mix = (((num11 & 0x40) != 0) ? skeletonInput.ReadFloat() : 1f);
						}
						if ((num11 & 0x80) != 0)
						{
							setupPose3.softness = skeletonInput.ReadFloat() * num;
						}
						items3[l] = ikConstraintData;
						break;
					}
					case 2:
					{
						TransformConstraintData transformConstraintData = new TransformConstraintData(name3);
						int num9;
						BoneData[] items6 = transformConstraintData.bones.EnsureSize(num9 = skeletonInput.ReadInt(optimizePositive: true)).Items;
						for (int num14 = 0; num14 < num9; num14++)
						{
							items6[num14] = items[skeletonInput.ReadInt(optimizePositive: true)];
						}
						transformConstraintData.source = items[skeletonInput.ReadInt(optimizePositive: true)];
						int num15 = skeletonInput.Read();
						transformConstraintData.skinRequired = (num15 & 1) != 0;
						transformConstraintData.localSource = (num15 & 2) != 0;
						transformConstraintData.localTarget = (num15 & 4) != 0;
						transformConstraintData.additive = (num15 & 8) != 0;
						transformConstraintData.clamp = (num15 & 0x10) != 0;
						TransformConstraintData.FromProperty[] items7 = transformConstraintData.properties.EnsureSize(num9 = num15 >> 5).Items;
						for (int num16 = 0; num16 < num9; num16++)
						{
							float num17 = 1f;
							TransformConstraintData.FromProperty fromProperty;
							switch (skeletonInput.ReadUByte())
							{
							case 0:
								fromProperty = new TransformConstraintData.FromRotate();
								break;
							case 1:
								fromProperty = new TransformConstraintData.FromX();
								num17 = num;
								break;
							case 2:
								fromProperty = new TransformConstraintData.FromY();
								num17 = num;
								break;
							case 3:
								fromProperty = new TransformConstraintData.FromScaleX();
								break;
							case 4:
								fromProperty = new TransformConstraintData.FromScaleY();
								break;
							case 5:
								fromProperty = new TransformConstraintData.FromShearY();
								break;
							default:
								fromProperty = null;
								break;
							}
							fromProperty.offset = skeletonInput.ReadFloat() * num17;
							int num18;
							TransformConstraintData.ToProperty[] items8 = fromProperty.to.EnsureSize(num18 = skeletonInput.ReadSByte()).Items;
							for (int num19 = 0; num19 < num18; num19++)
							{
								float num20 = 1f;
								TransformConstraintData.ToProperty toProperty;
								switch (skeletonInput.ReadUByte())
								{
								case 0:
									toProperty = new TransformConstraintData.ToRotate();
									break;
								case 1:
									toProperty = new TransformConstraintData.ToX();
									num20 = num;
									break;
								case 2:
									toProperty = new TransformConstraintData.ToY();
									num20 = num;
									break;
								case 3:
									toProperty = new TransformConstraintData.ToScaleX();
									break;
								case 4:
									toProperty = new TransformConstraintData.ToScaleY();
									break;
								case 5:
									toProperty = new TransformConstraintData.ToShearY();
									break;
								default:
									toProperty = null;
									break;
								}
								toProperty.offset = skeletonInput.ReadFloat() * num20;
								toProperty.max = skeletonInput.ReadFloat() * num20;
								toProperty.scale = skeletonInput.ReadFloat() * (num20 / num17);
								items8[num19] = toProperty;
							}
							items7[num16] = fromProperty;
						}
						num15 = skeletonInput.Read();
						if ((num15 & 1) != 0)
						{
							transformConstraintData.offsets[0] = skeletonInput.ReadFloat();
						}
						if ((num15 & 2) != 0)
						{
							transformConstraintData.offsets[1] = skeletonInput.ReadFloat() * num;
						}
						if ((num15 & 4) != 0)
						{
							transformConstraintData.offsets[2] = skeletonInput.ReadFloat() * num;
						}
						if ((num15 & 8) != 0)
						{
							transformConstraintData.offsets[3] = skeletonInput.ReadFloat();
						}
						if ((num15 & 0x10) != 0)
						{
							transformConstraintData.offsets[4] = skeletonInput.ReadFloat();
						}
						if ((num15 & 0x20) != 0)
						{
							transformConstraintData.offsets[5] = skeletonInput.ReadFloat();
						}
						num15 = skeletonInput.Read();
						TransformConstraintPose setupPose5 = transformConstraintData.setupPose;
						if ((num15 & 1) != 0)
						{
							setupPose5.mixRotate = skeletonInput.ReadFloat();
						}
						if ((num15 & 2) != 0)
						{
							setupPose5.mixX = skeletonInput.ReadFloat();
						}
						if ((num15 & 4) != 0)
						{
							setupPose5.mixY = skeletonInput.ReadFloat();
						}
						if ((num15 & 8) != 0)
						{
							setupPose5.mixScaleX = skeletonInput.ReadFloat();
						}
						if ((num15 & 0x10) != 0)
						{
							setupPose5.mixScaleY = skeletonInput.ReadFloat();
						}
						if ((num15 & 0x20) != 0)
						{
							setupPose5.mixShearY = skeletonInput.ReadFloat();
						}
						items3[l] = transformConstraintData;
						break;
					}
					case 1:
					{
						PathConstraintData pathConstraintData = new PathConstraintData(name3);
						int num9;
						BoneData[] items4 = pathConstraintData.bones.EnsureSize(num9 = skeletonInput.ReadInt(optimizePositive: true)).Items;
						for (int m = 0; m < num9; m++)
						{
							items4[m] = items[skeletonInput.ReadInt(optimizePositive: true)];
						}
						pathConstraintData.slot = items2[skeletonInput.ReadInt(optimizePositive: true)];
						int num10 = skeletonInput.Read();
						pathConstraintData.skinRequired = (num10 & 1) != 0;
						pathConstraintData.positionMode = (PositionMode)Enum.GetValues(typeof(PositionMode)).GetValue((num10 >> 1) & 1);
						pathConstraintData.spacingMode = (SpacingMode)Enum.GetValues(typeof(SpacingMode)).GetValue((num10 >> 2) & 3);
						pathConstraintData.rotateMode = (RotateMode)Enum.GetValues(typeof(RotateMode)).GetValue((num10 >> 4) & 3);
						if ((num10 & 0x80) != 0)
						{
							pathConstraintData.offsetRotation = skeletonInput.ReadFloat();
						}
						PathConstraintPose setupPose2 = pathConstraintData.setupPose;
						setupPose2.position = skeletonInput.ReadFloat();
						if (pathConstraintData.positionMode == PositionMode.Fixed)
						{
							setupPose2.position *= num;
						}
						setupPose2.spacing = skeletonInput.ReadFloat();
						if (pathConstraintData.spacingMode == SpacingMode.Length || pathConstraintData.spacingMode == SpacingMode.Fixed)
						{
							setupPose2.spacing *= num;
						}
						setupPose2.mixRotate = skeletonInput.ReadFloat();
						setupPose2.mixX = skeletonInput.ReadFloat();
						setupPose2.mixY = skeletonInput.ReadFloat();
						items3[l] = pathConstraintData;
						break;
					}
					case 3:
					{
						PhysicsConstraintData physicsConstraintData = new PhysicsConstraintData(name3);
						physicsConstraintData.bone = items[skeletonInput.ReadInt(optimizePositive: true)];
						int num12 = skeletonInput.Read();
						physicsConstraintData.skinRequired = (num12 & 1) != 0;
						if ((num12 & 2) != 0)
						{
							physicsConstraintData.x = skeletonInput.ReadFloat();
						}
						if ((num12 & 4) != 0)
						{
							physicsConstraintData.y = skeletonInput.ReadFloat();
						}
						if ((num12 & 8) != 0)
						{
							physicsConstraintData.rotate = skeletonInput.ReadFloat();
						}
						if ((num12 & 0x10) != 0)
						{
							float num13 = skeletonInput.ReadFloat();
							if (num13 < -2f)
							{
								physicsConstraintData.scaleYMode = ScaleYMode.Volume;
								num13 = -2f - num13;
							}
							else if (num13 < 0f)
							{
								physicsConstraintData.scaleYMode = ScaleYMode.Uniform;
								num13 = -1f - num13;
							}
							physicsConstraintData.scaleX = num13;
						}
						if ((num12 & 0x20) != 0)
						{
							physicsConstraintData.shearX = skeletonInput.ReadFloat();
						}
						physicsConstraintData.limit = (((num12 & 0x40) != 0) ? skeletonInput.ReadFloat() : 5000f) * num;
						physicsConstraintData.step = 1f / (float)(int)skeletonInput.ReadUByte();
						PhysicsConstraintPose setupPose4 = physicsConstraintData.setupPose;
						setupPose4.inertia = skeletonInput.ReadFloat();
						setupPose4.strength = skeletonInput.ReadFloat();
						setupPose4.damping = skeletonInput.ReadFloat();
						setupPose4.massInverse = (((num12 & 0x80) != 0) ? skeletonInput.ReadFloat() : 1f);
						setupPose4.wind = skeletonInput.ReadFloat();
						setupPose4.gravity = skeletonInput.ReadFloat();
						num12 = skeletonInput.Read();
						if ((num12 & 1) != 0)
						{
							physicsConstraintData.inertiaGlobal = true;
						}
						if ((num12 & 2) != 0)
						{
							physicsConstraintData.strengthGlobal = true;
						}
						if ((num12 & 4) != 0)
						{
							physicsConstraintData.dampingGlobal = true;
						}
						if ((num12 & 8) != 0)
						{
							physicsConstraintData.massGlobal = true;
						}
						if ((num12 & 0x10) != 0)
						{
							physicsConstraintData.windGlobal = true;
						}
						if ((num12 & 0x20) != 0)
						{
							physicsConstraintData.gravityGlobal = true;
						}
						if ((num12 & 0x40) != 0)
						{
							physicsConstraintData.mixGlobal = true;
						}
						setupPose4.mix = (((num12 & 0x80) != 0) ? skeletonInput.ReadFloat() : 1f);
						items3[l] = physicsConstraintData;
						break;
					}
					case 4:
					{
						SliderData sliderData = new SliderData(name3);
						int num6 = skeletonInput.Read();
						sliderData.skinRequired = (num6 & 1) != 0;
						sliderData.loop = (num6 & 2) != 0;
						sliderData.additive = (num6 & 4) != 0;
						if ((num6 & 8) != 0)
						{
							float time = skeletonInput.ReadFloat();
							if (!flag || (num6 & 0x40) == 0)
							{
								sliderData.setupPose.time = time;
							}
						}
						if ((num6 & 0x10) != 0)
						{
							sliderData.setupPose.mix = (((num6 & 0x20) != 0) ? skeletonInput.ReadFloat() : 1f);
						}
						if ((num6 & 0x40) != 0)
						{
							sliderData.local = (num6 & 0x80) != 0;
							sliderData.bone = items[skeletonInput.ReadInt(optimizePositive: true)];
							float num7 = skeletonInput.ReadFloat();
							float num8 = 1f;
							switch (skeletonInput.ReadUByte())
							{
							case 0:
								sliderData.property = new TransformConstraintData.FromRotate();
								break;
							case 1:
								num8 = num;
								sliderData.property = new TransformConstraintData.FromX();
								break;
							case 2:
								num8 = num;
								sliderData.property = new TransformConstraintData.FromY();
								break;
							case 3:
								sliderData.property = new TransformConstraintData.FromScaleX();
								break;
							case 4:
								sliderData.property = new TransformConstraintData.FromScaleY();
								break;
							case 5:
								sliderData.property = new TransformConstraintData.FromShearY();
								break;
							default:
								sliderData.property = null;
								break;
							}
							sliderData.property.offset = num7 * num8;
							sliderData.offset = skeletonInput.ReadFloat();
							sliderData.scale = skeletonInput.ReadFloat() / num8;
						}
						items3[l] = sliderData;
						break;
					}
					}
				}
				Skin skin = ReadSkin(skeletonInput, skeletonData, defaultSkin: true, flag);
				if (skin != null)
				{
					skeletonData.defaultSkin = skin;
					skeletonData.skins.Add(skin);
				}
				int num21 = skeletonData.skins.Count;
				object[] items9 = skeletonData.skins.EnsureSize(num3 = num21 + skeletonInput.ReadInt(optimizePositive: true)).Items;
				array = items9;
				for (; num21 < num3; num21++)
				{
					array[num21] = ReadSkin(skeletonInput, skeletonData, defaultSkin: false, flag);
				}
				num3 = linkedMeshes.Count;
				for (int num22 = 0; num22 < num3; num22++)
				{
					LinkedMesh linkedMesh = linkedMeshes[num22];
					Attachment attachment = skeletonData.skins.Items[linkedMesh.skinIndex].GetAttachment(linkedMesh.sourceIndex, linkedMesh.source);
					if (attachment == null)
					{
						throw new Exception("Source mesh not found: " + linkedMesh.source);
					}
					linkedMesh.mesh.TimelineAttachment = (linkedMesh.inheritTimelines ? attachment : linkedMesh.mesh);
					linkedMesh.mesh.SourceMesh = (MeshAttachment)attachment;
					linkedMesh.mesh.UpdateSequence();
				}
				linkedMeshes.Clear();
				items9 = skeletonData.events.EnsureSize(num3 = skeletonInput.ReadInt(optimizePositive: true)).Items;
				array = items9;
				for (int num23 = 0; num23 < num3; num23++)
				{
					EventData eventData = new EventData(skeletonInput.ReadString());
					Event setupPose6 = eventData.setupPose;
					setupPose6.intValue = skeletonInput.ReadInt(optimizePositive: false);
					setupPose6.floatValue = skeletonInput.ReadFloat();
					setupPose6.stringValue = skeletonInput.ReadString();
					eventData.AudioPath = skeletonInput.ReadString();
					if (eventData.AudioPath != null)
					{
						setupPose6.volume = skeletonInput.ReadFloat();
						setupPose6.balance = skeletonInput.ReadFloat();
					}
					array[num23] = eventData;
				}
				Animation[] items10 = skeletonData.animations.EnsureSize(num3 = skeletonInput.ReadInt(optimizePositive: true)).Items;
				for (int num24 = 0; num24 < num3; num24++)
				{
					items10[num24] = ReadAnimation(skeletonInput, skeletonInput.ReadString(), skeletonData, flag);
				}
				for (int num25 = 0; num25 < num5; num25++)
				{
					if (items3[num25] is SliderData sliderData2)
					{
						sliderData2.animation = items10[skeletonInput.ReadInt(optimizePositive: true)];
					}
				}
				return skeletonData;
			}
			catch (IOException innerException)
			{
				if (text != null)
				{
					throw new SerializationException("Error reading binary skeleton data, version: " + text, innerException);
				}
				throw new SerializationException("Error binary skeleton data.", innerException);
			}
		}

		private Skin ReadSkin(SkeletonInput input, SkeletonData skeletonData, bool defaultSkin, bool nonessential)
		{
			int num;
			Skin skin;
			if (defaultSkin)
			{
				num = input.ReadInt(optimizePositive: true);
				if (num == 0)
				{
					return null;
				}
				skin = new Skin("default");
			}
			else
			{
				skin = new Skin(input.ReadString());
				if (nonessential)
				{
					input.ReadInt();
				}
				object[] items = skeletonData.bones.Items;
				object[] array = items;
				int num2;
				items = skin.bones.EnsureSize(num2 = input.ReadInt(optimizePositive: true)).Items;
				object[] array2 = items;
				for (int i = 0; i < num2; i++)
				{
					array2[i] = array[input.ReadInt(optimizePositive: true)];
				}
				items = skeletonData.constraints.Items;
				array = items;
				items = skin.constraints.EnsureSize(num2 = input.ReadInt(optimizePositive: true)).Items;
				array2 = items;
				for (int j = 0; j < num2; j++)
				{
					array2[j] = array[input.ReadInt(optimizePositive: true)];
				}
				num = input.ReadInt(optimizePositive: true);
			}
			for (int k = 0; k < num; k++)
			{
				int slotIndex = input.ReadInt(optimizePositive: true);
				int l = 0;
				for (int num3 = input.ReadInt(optimizePositive: true); l < num3; l++)
				{
					string placeholder = input.ReadStringRef();
					Attachment attachment = ReadAttachment(input, skeletonData, skin, slotIndex, placeholder, nonessential);
					if (attachment != null)
					{
						skin.SetAttachment(slotIndex, placeholder, attachment);
					}
				}
			}
			return skin;
		}

		private Attachment ReadAttachment(SkeletonInput input, SkeletonData skeletonData, Skin skin, int slotIndex, string placeholder, bool nonessential)
		{
			float num = scale;
			int num2 = input.ReadUByte();
			string text = (((num2 & 8) != 0) ? input.ReadStringRef() : placeholder);
			switch ((AttachmentType)(num2 & 7))
			{
			case AttachmentType.Region:
			{
				string text2 = (((num2 & 0x10) != 0) ? input.ReadStringRef() : null);
				uint rgba = (((num2 & 0x20) != 0) ? ((uint)input.ReadInt()) : uint.MaxValue);
				Sequence sequence = ReadSequence(input, (num2 & 0x40) != 0);
				float rotation = (((num2 & 0x80) != 0) ? input.ReadFloat() : 0f);
				float num4 = input.ReadFloat();
				float num5 = input.ReadFloat();
				float scaleX = input.ReadFloat();
				float scaleY = input.ReadFloat();
				float num6 = input.ReadFloat();
				float num7 = input.ReadFloat();
				if (text2 == null)
				{
					text2 = text;
				}
				RegionAttachment regionAttachment = attachmentLoader.NewRegionAttachment(skin, placeholder, text, text2, sequence);
				if (regionAttachment == null)
				{
					return null;
				}
				regionAttachment.Path = text2;
				regionAttachment.x = num4 * num;
				regionAttachment.y = num5 * num;
				regionAttachment.scaleX = scaleX;
				regionAttachment.scaleY = scaleY;
				regionAttachment.rotation = rotation;
				regionAttachment.width = num6 * num;
				regionAttachment.height = num7 * num;
				regionAttachment.SetColor(rgba.RGBA8888ToColor());
				regionAttachment.UpdateSequence();
				return regionAttachment;
			}
			case AttachmentType.Boundingbox:
			{
				Vertices vertices2 = ReadVertices(input, (num2 & 0x10) != 0);
				if (nonessential)
				{
					input.ReadInt();
				}
				BoundingBoxAttachment boundingBoxAttachment = attachmentLoader.NewBoundingBoxAttachment(skin, placeholder, text);
				if (boundingBoxAttachment == null)
				{
					return null;
				}
				boundingBoxAttachment.worldVerticesLength = vertices2.length;
				boundingBoxAttachment.vertices = vertices2.vertices;
				boundingBoxAttachment.bones = vertices2.bones;
				return boundingBoxAttachment;
			}
			case AttachmentType.Mesh:
			{
				string path = (((num2 & 0x10) != 0) ? input.ReadStringRef() : text);
				uint rgba2 = (((num2 & 0x20) != 0) ? ((uint)input.ReadInt()) : uint.MaxValue);
				Sequence sequence2 = ReadSequence(input, (num2 & 0x40) != 0);
				int num8 = input.ReadInt(optimizePositive: true);
				Vertices vertices3 = ReadVertices(input, (num2 & 0x80) != 0);
				float[] regionUVs = ReadFloatArray(input, vertices3.length, 1f);
				int[] triangles = ReadShortArray(input, (vertices3.length - num8 - 2) * 3);
				int num9 = input.ReadInt(optimizePositive: true);
				int[] array = null;
				if (num9 > 0)
				{
					array = new int[num9];
					for (int i = 0; i < num9; i++)
					{
						array[i] = input.ReadInt(optimizePositive: true);
					}
				}
				int[] edges = null;
				float num10 = 0f;
				float num11 = 0f;
				if (nonessential)
				{
					edges = ReadShortArray(input, input.ReadInt(optimizePositive: true));
					num10 = input.ReadFloat();
					num11 = input.ReadFloat();
				}
				MeshAttachment meshAttachment = attachmentLoader.NewMeshAttachment(skin, placeholder, text, path, sequence2);
				if (meshAttachment == null)
				{
					return null;
				}
				meshAttachment.Path = path;
				meshAttachment.SetColor(rgba2.RGBA8888ToColor());
				meshAttachment.HullLength = num8 << 1;
				meshAttachment.bones = vertices3.bones;
				meshAttachment.vertices = vertices3.vertices;
				meshAttachment.WorldVerticesLength = vertices3.length;
				meshAttachment.regionUVs = regionUVs;
				meshAttachment.triangles = triangles;
				if (array != null)
				{
					meshAttachment.TimelineSlots = array;
				}
				if (nonessential)
				{
					meshAttachment.Edges = edges;
					meshAttachment.Width = num10 * num;
					meshAttachment.Height = num11 * num;
				}
				meshAttachment.UpdateSequence();
				return meshAttachment;
			}
			case AttachmentType.Linkedmesh:
			{
				string path2 = (((num2 & 0x10) != 0) ? input.ReadStringRef() : text);
				uint rgba3 = (((num2 & 0x20) != 0) ? ((uint)input.ReadInt()) : uint.MaxValue);
				Sequence sequence3 = ReadSequence(input, (num2 & 0x40) != 0);
				bool inheritTimelines = (num2 & 0x80) != 0;
				int sourceIndex = input.ReadInt(optimizePositive: true);
				int skinIndex = input.ReadInt(optimizePositive: true);
				string source = input.ReadStringRef();
				float num14 = 0f;
				float num15 = 0f;
				if (nonessential)
				{
					num14 = input.ReadFloat();
					num15 = input.ReadFloat();
				}
				MeshAttachment meshAttachment2 = attachmentLoader.NewMeshAttachment(skin, placeholder, text, path2, sequence3);
				if (meshAttachment2 == null)
				{
					return null;
				}
				meshAttachment2.Path = path2;
				meshAttachment2.SetColor(rgba3.RGBA8888ToColor());
				if (nonessential)
				{
					meshAttachment2.Width = num14 * num;
					meshAttachment2.Height = num15 * num;
				}
				linkedMeshes.Add(new LinkedMesh(meshAttachment2, skinIndex, slotIndex, sourceIndex, source, inheritTimelines));
				return meshAttachment2;
			}
			case AttachmentType.Path:
			{
				bool closed = (num2 & 0x10) != 0;
				bool constantSpeed = (num2 & 0x20) != 0;
				Vertices vertices4 = ReadVertices(input, (num2 & 0x40) != 0);
				float[] lengths = ReadFloatArray(input, vertices4.length / 6, num);
				if (nonessential)
				{
					input.ReadInt();
				}
				PathAttachment pathAttachment = attachmentLoader.NewPathAttachment(skin, placeholder, text);
				if (pathAttachment == null)
				{
					return null;
				}
				pathAttachment.closed = closed;
				pathAttachment.constantSpeed = constantSpeed;
				pathAttachment.worldVerticesLength = vertices4.length;
				pathAttachment.vertices = vertices4.vertices;
				pathAttachment.bones = vertices4.bones;
				pathAttachment.lengths = lengths;
				return pathAttachment;
			}
			case AttachmentType.Point:
			{
				float rotation2 = input.ReadFloat();
				float num12 = input.ReadFloat();
				float num13 = input.ReadFloat();
				if (nonessential)
				{
					input.ReadInt();
				}
				PointAttachment pointAttachment = attachmentLoader.NewPointAttachment(skin, placeholder, text);
				if (pointAttachment == null)
				{
					return null;
				}
				pointAttachment.x = num12 * num;
				pointAttachment.y = num13 * num;
				pointAttachment.rotation = rotation2;
				return pointAttachment;
			}
			case AttachmentType.Clipping:
			{
				int num3 = input.ReadInt(optimizePositive: true);
				Vertices vertices = ReadVertices(input, (num2 & 0x10) != 0);
				if (nonessential)
				{
					input.ReadInt();
				}
				ClippingAttachment clippingAttachment = attachmentLoader.NewClippingAttachment(skin, placeholder, text);
				if (clippingAttachment == null)
				{
					return null;
				}
				clippingAttachment.EndSlot = skeletonData.slots.Items[num3];
				clippingAttachment.Convex = (num2 & 0x20) != 0;
				clippingAttachment.Inverse = (num2 & 0x40) != 0;
				clippingAttachment.worldVerticesLength = vertices.length;
				clippingAttachment.vertices = vertices.vertices;
				clippingAttachment.bones = vertices.bones;
				return clippingAttachment;
			}
			default:
				return null;
			}
		}

		private Sequence ReadSequence(SkeletonInput input, bool hasPathSuffix)
		{
			if (!hasPathSuffix)
			{
				return new Sequence(1, pathSuffix: false);
			}
			return new Sequence(input.ReadInt(optimizePositive: true), pathSuffix: true)
			{
				Start = input.ReadInt(optimizePositive: true),
				Digits = input.ReadInt(optimizePositive: true),
				SetupIndex = input.ReadInt(optimizePositive: true)
			};
		}

		private Vertices ReadVertices(SkeletonInput input, bool weighted)
		{
			float num = scale;
			int num2 = input.ReadInt(optimizePositive: true);
			Vertices vertices = new Vertices();
			vertices.length = num2 << 1;
			if (!weighted)
			{
				vertices.vertices = ReadFloatArray(input, vertices.length, num);
				return vertices;
			}
			int num3 = input.ReadInt(optimizePositive: true);
			int[] array = new int[num3];
			float[] array2 = new float[(num3 - num2) * 3];
			int num4 = 0;
			int num5 = 0;
			while (num4 < num3)
			{
				int num6 = input.ReadInt(optimizePositive: true);
				array[num4++] = num6;
				int num7 = 0;
				while (num7 < num6)
				{
					array[num4++] = input.ReadInt(optimizePositive: true);
					array2[num5] = input.ReadFloat() * num;
					array2[num5 + 1] = input.ReadFloat() * num;
					array2[num5 + 2] = input.ReadFloat();
					num7++;
					num5 += 3;
				}
			}
			vertices.vertices = array2;
			vertices.bones = array;
			return vertices;
		}

		private float[] ReadFloatArray(SkeletonInput input, int n, float scale)
		{
			float[] array = new float[n];
			if (scale == 1f)
			{
				for (int i = 0; i < n; i++)
				{
					array[i] = input.ReadFloat();
				}
			}
			else
			{
				for (int j = 0; j < n; j++)
				{
					array[j] = input.ReadFloat() * scale;
				}
			}
			return array;
		}

		private int[] ReadShortArray(SkeletonInput input, int n)
		{
			int[] array = new int[n];
			for (int i = 0; i < n; i++)
			{
				array[i] = input.ReadInt(optimizePositive: true);
			}
			return array;
		}

		private Animation ReadAnimation(SkeletonInput input, string name, SkeletonData skeletonData, bool nonessential)
		{
			ExposedList<Timeline> exposedList = new ExposedList<Timeline>(input.ReadInt(optimizePositive: true));
			float num = scale;
			int i = 0;
			for (int num2 = input.ReadInt(optimizePositive: true); i < num2; i++)
			{
				int slotIndex = input.ReadInt(optimizePositive: true);
				int j = 0;
				for (int num3 = input.ReadInt(optimizePositive: true); j < num3; j++)
				{
					int num4 = input.ReadUByte();
					int num5 = input.ReadInt(optimizePositive: true);
					int num6 = num5 - 1;
					switch (num4)
					{
					case 0:
					{
						AttachmentTimeline attachmentTimeline = new AttachmentTimeline(num5, slotIndex);
						for (int k = 0; k < num5; k++)
						{
							attachmentTimeline.SetFrame(k, input.ReadFloat(), input.ReadStringRef());
						}
						exposedList.Add(attachmentTimeline);
						break;
					}
					case 1:
					{
						RGBATimeline rGBATimeline = new RGBATimeline(num5, input.ReadInt(optimizePositive: true), slotIndex);
						float num31 = input.ReadFloat();
						float num32 = (float)input.Read() / 255f;
						float num33 = (float)input.Read() / 255f;
						float num34 = (float)input.Read() / 255f;
						float num35 = (float)input.Read() / 255f;
						int num36 = 0;
						int num37 = 0;
						while (true)
						{
							rGBATimeline.SetFrame(num36, num31, num32, num33, num34, num35);
							if (num36 == num6)
							{
								break;
							}
							float num38 = input.ReadFloat();
							float num39 = (float)input.Read() / 255f;
							float num40 = (float)input.Read() / 255f;
							float num41 = (float)input.Read() / 255f;
							float num42 = (float)input.Read() / 255f;
							switch (input.ReadUByte())
							{
							case 1:
								rGBATimeline.SetStepped(num36);
								break;
							case 2:
								SetBezier(input, rGBATimeline, num37++, num36, 0, num31, num38, num32, num39, 1f);
								SetBezier(input, rGBATimeline, num37++, num36, 1, num31, num38, num33, num40, 1f);
								SetBezier(input, rGBATimeline, num37++, num36, 2, num31, num38, num34, num41, 1f);
								SetBezier(input, rGBATimeline, num37++, num36, 3, num31, num38, num35, num42, 1f);
								break;
							}
							num31 = num38;
							num32 = num39;
							num33 = num40;
							num34 = num41;
							num35 = num42;
							num36++;
						}
						exposedList.Add(rGBATimeline);
						break;
					}
					case 2:
					{
						RGBTimeline rGBTimeline = new RGBTimeline(num5, input.ReadInt(optimizePositive: true), slotIndex);
						float num59 = input.ReadFloat();
						float num60 = (float)input.Read() / 255f;
						float num61 = (float)input.Read() / 255f;
						float num62 = (float)input.Read() / 255f;
						int num63 = 0;
						int num64 = 0;
						while (true)
						{
							rGBTimeline.SetFrame(num63, num59, num60, num61, num62);
							if (num63 == num6)
							{
								break;
							}
							float num65 = input.ReadFloat();
							float num66 = (float)input.Read() / 255f;
							float num67 = (float)input.Read() / 255f;
							float num68 = (float)input.Read() / 255f;
							switch (input.ReadUByte())
							{
							case 1:
								rGBTimeline.SetStepped(num63);
								break;
							case 2:
								SetBezier(input, rGBTimeline, num64++, num63, 0, num59, num65, num60, num66, 1f);
								SetBezier(input, rGBTimeline, num64++, num63, 1, num59, num65, num61, num67, 1f);
								SetBezier(input, rGBTimeline, num64++, num63, 2, num59, num65, num62, num68, 1f);
								break;
							}
							num59 = num65;
							num60 = num66;
							num61 = num67;
							num62 = num68;
							num63++;
						}
						exposedList.Add(rGBTimeline);
						break;
					}
					case 3:
					{
						RGBA2Timeline rGBA2Timeline = new RGBA2Timeline(num5, input.ReadInt(optimizePositive: true), slotIndex);
						float num13 = input.ReadFloat();
						float num14 = (float)input.Read() / 255f;
						float num15 = (float)input.Read() / 255f;
						float num16 = (float)input.Read() / 255f;
						float num17 = (float)input.Read() / 255f;
						float num18 = (float)input.Read() / 255f;
						float num19 = (float)input.Read() / 255f;
						float num20 = (float)input.Read() / 255f;
						int num21 = 0;
						int num22 = 0;
						while (true)
						{
							rGBA2Timeline.SetFrame(num21, num13, num14, num15, num16, num17, num18, num19, num20);
							if (num21 == num6)
							{
								break;
							}
							float num23 = input.ReadFloat();
							float num24 = (float)input.Read() / 255f;
							float num25 = (float)input.Read() / 255f;
							float num26 = (float)input.Read() / 255f;
							float num27 = (float)input.Read() / 255f;
							float num28 = (float)input.Read() / 255f;
							float num29 = (float)input.Read() / 255f;
							float num30 = (float)input.Read() / 255f;
							switch (input.ReadUByte())
							{
							case 1:
								rGBA2Timeline.SetStepped(num21);
								break;
							case 2:
								SetBezier(input, rGBA2Timeline, num22++, num21, 0, num13, num23, num14, num24, 1f);
								SetBezier(input, rGBA2Timeline, num22++, num21, 1, num13, num23, num15, num25, 1f);
								SetBezier(input, rGBA2Timeline, num22++, num21, 2, num13, num23, num16, num26, 1f);
								SetBezier(input, rGBA2Timeline, num22++, num21, 3, num13, num23, num17, num27, 1f);
								SetBezier(input, rGBA2Timeline, num22++, num21, 4, num13, num23, num18, num28, 1f);
								SetBezier(input, rGBA2Timeline, num22++, num21, 5, num13, num23, num19, num29, 1f);
								SetBezier(input, rGBA2Timeline, num22++, num21, 6, num13, num23, num20, num30, 1f);
								break;
							}
							num13 = num23;
							num14 = num24;
							num15 = num25;
							num16 = num26;
							num17 = num27;
							num18 = num28;
							num19 = num29;
							num20 = num30;
							num21++;
						}
						exposedList.Add(rGBA2Timeline);
						break;
					}
					case 4:
					{
						RGB2Timeline rGB2Timeline = new RGB2Timeline(num5, input.ReadInt(optimizePositive: true), slotIndex);
						float num43 = input.ReadFloat();
						float num44 = (float)input.Read() / 255f;
						float num45 = (float)input.Read() / 255f;
						float num46 = (float)input.Read() / 255f;
						float num47 = (float)input.Read() / 255f;
						float num48 = (float)input.Read() / 255f;
						float num49 = (float)input.Read() / 255f;
						int num50 = 0;
						int num51 = 0;
						while (true)
						{
							rGB2Timeline.SetFrame(num50, num43, num44, num45, num46, num47, num48, num49);
							if (num50 == num6)
							{
								break;
							}
							float num52 = input.ReadFloat();
							float num53 = (float)input.Read() / 255f;
							float num54 = (float)input.Read() / 255f;
							float num55 = (float)input.Read() / 255f;
							float num56 = (float)input.Read() / 255f;
							float num57 = (float)input.Read() / 255f;
							float num58 = (float)input.Read() / 255f;
							switch (input.ReadUByte())
							{
							case 1:
								rGB2Timeline.SetStepped(num50);
								break;
							case 2:
								SetBezier(input, rGB2Timeline, num51++, num50, 0, num43, num52, num44, num53, 1f);
								SetBezier(input, rGB2Timeline, num51++, num50, 1, num43, num52, num45, num54, 1f);
								SetBezier(input, rGB2Timeline, num51++, num50, 2, num43, num52, num46, num55, 1f);
								SetBezier(input, rGB2Timeline, num51++, num50, 3, num43, num52, num47, num56, 1f);
								SetBezier(input, rGB2Timeline, num51++, num50, 4, num43, num52, num48, num57, 1f);
								SetBezier(input, rGB2Timeline, num51++, num50, 5, num43, num52, num49, num58, 1f);
								break;
							}
							num43 = num52;
							num44 = num53;
							num45 = num54;
							num46 = num55;
							num47 = num56;
							num48 = num57;
							num49 = num58;
							num50++;
						}
						exposedList.Add(rGB2Timeline);
						break;
					}
					case 5:
					{
						AlphaTimeline alphaTimeline = new AlphaTimeline(num5, input.ReadInt(optimizePositive: true), slotIndex);
						float num7 = input.ReadFloat();
						float num8 = (float)input.Read() / 255f;
						int num9 = 0;
						int num10 = 0;
						while (true)
						{
							alphaTimeline.SetFrame(num9, num7, num8);
							if (num9 == num6)
							{
								break;
							}
							float num11 = input.ReadFloat();
							float num12 = (float)input.Read() / 255f;
							switch (input.ReadUByte())
							{
							case 1:
								alphaTimeline.SetStepped(num9);
								break;
							case 2:
								SetBezier(input, alphaTimeline, num10++, num9, 0, num7, num11, num8, num12, 1f);
								break;
							}
							num7 = num11;
							num8 = num12;
							num9++;
						}
						exposedList.Add(alphaTimeline);
						break;
					}
					}
				}
			}
			int num69 = input.ReadInt(optimizePositive: true);
			ExposedList<int> exposedList2 = new ExposedList<int>(num69);
			for (int l = 0; l < num69; l++)
			{
				int num70 = input.ReadInt(optimizePositive: true);
				exposedList2.Add(num70);
				int m = 0;
				for (int num71 = input.ReadInt(optimizePositive: true); m < num71; m++)
				{
					int num72 = input.ReadUByte();
					int num73 = input.ReadInt(optimizePositive: true);
					if (num72 == 10)
					{
						InheritTimeline inheritTimeline = new InheritTimeline(num73, num70);
						for (int n = 0; n < num73; n++)
						{
							inheritTimeline.SetFrame(n, input.ReadFloat(), InheritEnum.Values[input.ReadUByte()]);
						}
						exposedList.Add(inheritTimeline);
						continue;
					}
					int bezierCount = input.ReadInt(optimizePositive: true);
					switch (num72)
					{
					case 0:
						ReadTimeline(input, exposedList, new RotateTimeline(num73, bezierCount, num70), 1f);
						break;
					case 1:
						ReadTimeline(input, exposedList, new TranslateTimeline(num73, bezierCount, num70), num);
						break;
					case 2:
						ReadTimeline(input, exposedList, new TranslateXTimeline(num73, bezierCount, num70), num);
						break;
					case 3:
						ReadTimeline(input, exposedList, new TranslateYTimeline(num73, bezierCount, num70), num);
						break;
					case 4:
						ReadTimeline(input, exposedList, new ScaleTimeline(num73, bezierCount, num70), 1f);
						break;
					case 5:
						ReadTimeline(input, exposedList, new ScaleXTimeline(num73, bezierCount, num70), 1f);
						break;
					case 6:
						ReadTimeline(input, exposedList, new ScaleYTimeline(num73, bezierCount, num70), 1f);
						break;
					case 7:
						ReadTimeline(input, exposedList, new ShearTimeline(num73, bezierCount, num70), 1f);
						break;
					case 8:
						ReadTimeline(input, exposedList, new ShearXTimeline(num73, bezierCount, num70), 1f);
						break;
					case 9:
						ReadTimeline(input, exposedList, new ShearYTimeline(num73, bezierCount, num70), 1f);
						break;
					}
				}
			}
			int num74 = 0;
			for (int num75 = input.ReadInt(optimizePositive: true); num74 < num75; num74++)
			{
				int constraintIndex = input.ReadInt(optimizePositive: true);
				int num76 = input.ReadInt(optimizePositive: true);
				int num77 = num76 - 1;
				IkConstraintTimeline ikConstraintTimeline = new IkConstraintTimeline(num76, input.ReadInt(optimizePositive: true), constraintIndex);
				int num78 = input.Read();
				float num79 = input.ReadFloat();
				float num80;
				if ((num78 & 1) != 0)
				{
					num80 = (((num78 & 2) != 0) ? input.ReadFloat() : 1f);
				}
				else
				{
					num80 = 0f;
				}
				float num81 = (((num78 & 4) != 0) ? (input.ReadFloat() * num) : 0f);
				int num82 = 0;
				int num83 = 0;
				while (true)
				{
					ikConstraintTimeline.SetFrame(num82, num79, num80, num81, ((num78 & 8) != 0) ? 1 : (-1), (num78 & 0x10) != 0, (num78 & 0x20) != 0);
					if (num82 == num77)
					{
						break;
					}
					num78 = input.Read();
					float num84 = input.ReadFloat();
					float num85;
					if ((num78 & 1) != 0)
					{
						num85 = (((num78 & 2) != 0) ? input.ReadFloat() : 1f);
					}
					else
					{
						num85 = 0f;
					}
					float num86 = (((num78 & 4) != 0) ? (input.ReadFloat() * num) : 0f);
					if ((num78 & 0x40) != 0)
					{
						ikConstraintTimeline.SetStepped(num82);
					}
					else if ((num78 & 0x80) != 0)
					{
						SetBezier(input, ikConstraintTimeline, num83++, num82, 0, num79, num84, num80, num85, 1f);
						SetBezier(input, ikConstraintTimeline, num83++, num82, 1, num79, num84, num81, num86, num);
					}
					num79 = num84;
					num80 = num85;
					num81 = num86;
					num82++;
				}
				exposedList.Add(ikConstraintTimeline);
			}
			int num87 = 0;
			for (int num88 = input.ReadInt(optimizePositive: true); num87 < num88; num87++)
			{
				int constraintIndex2 = input.ReadInt(optimizePositive: true);
				int num89 = input.ReadInt(optimizePositive: true);
				int num90 = num89 - 1;
				TransformConstraintTimeline transformConstraintTimeline = new TransformConstraintTimeline(num89, input.ReadInt(optimizePositive: true), constraintIndex2);
				float num91 = input.ReadFloat();
				float num92 = input.ReadFloat();
				float num93 = input.ReadFloat();
				float num94 = input.ReadFloat();
				float num95 = input.ReadFloat();
				float num96 = input.ReadFloat();
				float num97 = input.ReadFloat();
				int num98 = 0;
				int num99 = 0;
				while (true)
				{
					transformConstraintTimeline.SetFrame(num98, num91, num92, num93, num94, num95, num96, num97);
					if (num98 == num90)
					{
						break;
					}
					float num100 = input.ReadFloat();
					float num101 = input.ReadFloat();
					float num102 = input.ReadFloat();
					float num103 = input.ReadFloat();
					float num104 = input.ReadFloat();
					float num105 = input.ReadFloat();
					float num106 = input.ReadFloat();
					switch (input.ReadUByte())
					{
					case 1:
						transformConstraintTimeline.SetStepped(num98);
						break;
					case 2:
						SetBezier(input, transformConstraintTimeline, num99++, num98, 0, num91, num100, num92, num101, 1f);
						SetBezier(input, transformConstraintTimeline, num99++, num98, 1, num91, num100, num93, num102, 1f);
						SetBezier(input, transformConstraintTimeline, num99++, num98, 2, num91, num100, num94, num103, 1f);
						SetBezier(input, transformConstraintTimeline, num99++, num98, 3, num91, num100, num95, num104, 1f);
						SetBezier(input, transformConstraintTimeline, num99++, num98, 4, num91, num100, num96, num105, 1f);
						SetBezier(input, transformConstraintTimeline, num99++, num98, 5, num91, num100, num97, num106, 1f);
						break;
					}
					num91 = num100;
					num92 = num101;
					num93 = num102;
					num94 = num103;
					num95 = num104;
					num96 = num105;
					num97 = num106;
					num98++;
				}
				exposedList.Add(transformConstraintTimeline);
			}
			int num107 = 0;
			for (int num108 = input.ReadInt(optimizePositive: true); num107 < num108; num107++)
			{
				int num109 = input.ReadInt(optimizePositive: true);
				PathConstraintData pathConstraintData = (PathConstraintData)skeletonData.constraints.Items[num109];
				int num110 = 0;
				for (int num111 = input.ReadInt(optimizePositive: true); num110 < num111; num110++)
				{
					int num112 = input.ReadUByte();
					int frameCount = input.ReadInt(optimizePositive: true);
					int bezierCount2 = input.ReadInt(optimizePositive: true);
					switch (num112)
					{
					case 0:
						ReadTimeline(input, exposedList, new PathConstraintPositionTimeline(frameCount, bezierCount2, num109), (pathConstraintData.positionMode == PositionMode.Fixed) ? num : 1f);
						break;
					case 1:
						ReadTimeline(input, exposedList, new PathConstraintSpacingTimeline(frameCount, bezierCount2, num109), (pathConstraintData.spacingMode == SpacingMode.Length || pathConstraintData.spacingMode == SpacingMode.Fixed) ? num : 1f);
						break;
					case 2:
					{
						PathConstraintMixTimeline pathConstraintMixTimeline = new PathConstraintMixTimeline(frameCount, bezierCount2, num109);
						float num113 = input.ReadFloat();
						float num114 = input.ReadFloat();
						float num115 = input.ReadFloat();
						float num116 = input.ReadFloat();
						int num117 = 0;
						int num118 = 0;
						int num119 = pathConstraintMixTimeline.FrameCount - 1;
						while (true)
						{
							pathConstraintMixTimeline.SetFrame(num117, num113, num114, num115, num116);
							if (num117 == num119)
							{
								break;
							}
							float num120 = input.ReadFloat();
							float num121 = input.ReadFloat();
							float num122 = input.ReadFloat();
							float num123 = input.ReadFloat();
							switch (input.ReadUByte())
							{
							case 1:
								pathConstraintMixTimeline.SetStepped(num117);
								break;
							case 2:
								SetBezier(input, pathConstraintMixTimeline, num118++, num117, 0, num113, num120, num114, num121, 1f);
								SetBezier(input, pathConstraintMixTimeline, num118++, num117, 1, num113, num120, num115, num122, 1f);
								SetBezier(input, pathConstraintMixTimeline, num118++, num117, 2, num113, num120, num116, num123, 1f);
								break;
							}
							num113 = num120;
							num114 = num121;
							num115 = num122;
							num116 = num123;
							num117++;
						}
						exposedList.Add(pathConstraintMixTimeline);
						break;
					}
					}
				}
			}
			int num124 = 0;
			for (int num125 = input.ReadInt(optimizePositive: true); num124 < num125; num124++)
			{
				int constraintIndex3 = input.ReadInt(optimizePositive: true) - 1;
				int num126 = 0;
				for (int num127 = input.ReadInt(optimizePositive: true); num126 < num127; num126++)
				{
					int num128 = input.ReadUByte();
					int num129 = input.ReadInt(optimizePositive: true);
					if (num128 == 8)
					{
						PhysicsConstraintResetTimeline physicsConstraintResetTimeline = new PhysicsConstraintResetTimeline(num129, constraintIndex3);
						for (int num130 = 0; num130 < num129; num130++)
						{
							physicsConstraintResetTimeline.SetFrame(num130, input.ReadFloat());
						}
						exposedList.Add(physicsConstraintResetTimeline);
					}
					else
					{
						int bezierCount3 = input.ReadInt(optimizePositive: true);
						ReadTimeline(input, exposedList, num128 switch
						{
							0 => (CurveTimeline1)new PhysicsConstraintInertiaTimeline(num129, bezierCount3, constraintIndex3), 
							1 => new PhysicsConstraintStrengthTimeline(num129, bezierCount3, constraintIndex3), 
							2 => new PhysicsConstraintDampingTimeline(num129, bezierCount3, constraintIndex3), 
							4 => new PhysicsConstraintMassTimeline(num129, bezierCount3, constraintIndex3), 
							5 => new PhysicsConstraintWindTimeline(num129, bezierCount3, constraintIndex3), 
							6 => new PhysicsConstraintGravityTimeline(num129, bezierCount3, constraintIndex3), 
							7 => new PhysicsConstraintMixTimeline(num129, bezierCount3, constraintIndex3), 
							_ => throw new SerializationException(), 
						}, 1f);
					}
				}
			}
			int num131 = 0;
			for (int num132 = input.ReadInt(optimizePositive: true); num131 < num132; num131++)
			{
				int constraintIndex4 = input.ReadInt(optimizePositive: true);
				int num133 = 0;
				for (int num134 = input.ReadInt(optimizePositive: true); num133 < num134; num133++)
				{
					int num135 = input.ReadSByte();
					int frameCount2 = input.ReadInt(optimizePositive: true);
					int bezierCount4 = input.ReadInt(optimizePositive: true);
					ReadTimeline(input, exposedList, num135 switch
					{
						0 => (CurveTimeline1)new SliderTimeline(frameCount2, bezierCount4, constraintIndex4), 
						1 => new SliderMixTimeline(frameCount2, bezierCount4, constraintIndex4), 
						_ => throw new SerializationException(), 
					}, 1f);
				}
			}
			int num136 = 0;
			for (int num137 = input.ReadInt(optimizePositive: true); num136 < num137; num136++)
			{
				Skin skin = skeletonData.skins.Items[input.ReadInt(optimizePositive: true)];
				int num138 = 0;
				for (int num139 = input.ReadInt(optimizePositive: true); num138 < num139; num138++)
				{
					int slotIndex2 = input.ReadInt(optimizePositive: true);
					int num140 = 0;
					for (int num141 = input.ReadInt(optimizePositive: true); num140 < num141; num140++)
					{
						string text = input.ReadStringRef();
						Attachment attachment = skin.GetAttachment(slotIndex2, text);
						if (attachment == null)
						{
							throw new SerializationException("Timeline attachment not found: " + text);
						}
						int num142 = input.ReadUByte();
						int num143 = input.ReadInt(optimizePositive: true);
						int num144 = num143 - 1;
						switch (num142)
						{
						case 0:
						{
							VertexAttachment vertexAttachment = (VertexAttachment)attachment;
							bool flag = vertexAttachment.Bones != null;
							float[] vertices = vertexAttachment.Vertices;
							int num147 = (flag ? (vertices.Length / 3 << 1) : vertices.Length);
							DeformTimeline deformTimeline = new DeformTimeline(num143, input.ReadInt(optimizePositive: true), slotIndex2, vertexAttachment);
							float num148 = input.ReadFloat();
							int num149 = 0;
							int num150 = 0;
							while (true)
							{
								int num151 = input.ReadInt(optimizePositive: true);
								float[] array;
								if (num151 == 0)
								{
									array = (flag ? new float[num147] : vertices);
								}
								else
								{
									array = new float[num147];
									int num152 = input.ReadInt(optimizePositive: true);
									num151 += num152;
									if (num == 1f)
									{
										for (int num153 = num152; num153 < num151; num153++)
										{
											array[num153] = input.ReadFloat();
										}
									}
									else
									{
										for (int num154 = num152; num154 < num151; num154++)
										{
											array[num154] = input.ReadFloat() * num;
										}
									}
									if (!flag)
									{
										int num155 = 0;
										for (int num156 = array.Length; num155 < num156; num155++)
										{
											array[num155] += vertices[num155];
										}
									}
								}
								deformTimeline.SetFrame(num149, num148, array);
								if (num149 == num144)
								{
									break;
								}
								float num157 = input.ReadFloat();
								switch (input.ReadUByte())
								{
								case 1:
									deformTimeline.SetStepped(num149);
									break;
								case 2:
									SetBezier(input, deformTimeline, num150++, num149, 0, num148, num157, 0f, 1f, 1f);
									break;
								}
								num148 = num157;
								num149++;
							}
							exposedList.Add(deformTimeline);
							break;
						}
						case 1:
						{
							SequenceTimeline sequenceTimeline = new SequenceTimeline(num143, slotIndex2, attachment);
							for (int num145 = 0; num145 < num143; num145++)
							{
								float time = input.ReadFloat();
								int num146 = input.ReadInt();
								sequenceTimeline.SetFrame(num145, time, (SequenceMode)(num146 & 0xF), num146 >> 4, input.ReadFloat());
							}
							exposedList.Add(sequenceTimeline);
							break;
						}
						}
					}
				}
			}
			int count = skeletonData.slots.Count;
			int num158 = input.ReadInt(optimizePositive: true);
			if (num158 > 0)
			{
				DrawOrderTimeline drawOrderTimeline = new DrawOrderTimeline(num158);
				for (int num159 = 0; num159 < num158; num159++)
				{
					drawOrderTimeline.SetFrame(num159, input.ReadFloat(), ReadDrawOrder(input, count));
				}
				exposedList.Add(drawOrderTimeline);
			}
			int num160 = input.ReadInt(optimizePositive: true);
			for (int num161 = 0; num161 < num160; num161++)
			{
				int num162 = input.ReadInt(optimizePositive: true);
				int[] array2 = new int[num162];
				for (int num163 = 0; num163 < num162; num163++)
				{
					array2[num163] = input.ReadInt(optimizePositive: true);
				}
				int num164 = input.ReadInt(optimizePositive: true);
				DrawOrderFolderTimeline drawOrderFolderTimeline = new DrawOrderFolderTimeline(num164, array2, count);
				for (int num165 = 0; num165 < num164; num165++)
				{
					drawOrderFolderTimeline.SetFrame(num165, input.ReadFloat(), ReadDrawOrder(input, num162));
				}
				exposedList.Add(drawOrderFolderTimeline);
			}
			int num166 = input.ReadInt(optimizePositive: true);
			if (num166 > 0)
			{
				EventTimeline eventTimeline = new EventTimeline(num166);
				for (int num167 = 0; num167 < num166; num167++)
				{
					float time2 = input.ReadFloat();
					EventData eventData = skeletonData.events.Items[input.ReadInt(optimizePositive: true)];
					Event obj = new Event(time2, eventData);
					obj.intValue = input.ReadInt(optimizePositive: false);
					obj.floatValue = input.ReadFloat();
					obj.stringValue = input.ReadString();
					if (obj.stringValue == null)
					{
						obj.stringValue = eventData.setupPose.stringValue;
					}
					if (obj.data.AudioPath != null)
					{
						obj.volume = input.ReadFloat();
						obj.balance = input.ReadFloat();
					}
					eventTimeline.SetFrame(num167, obj);
				}
				exposedList.Add(eventTimeline);
			}
			float num168 = 0f;
			Timeline[] items = exposedList.Items;
			int num169 = 0;
			for (int count2 = exposedList.Count; num169 < count2; num169++)
			{
				num168 = Math.Max(num168, items[num169].Duration);
			}
			Animation animation = new Animation(name);
			animation.SetTimelines(exposedList, exposedList2);
			animation.Duration = num168;
			if (nonessential)
			{
				input.ReadInt();
			}
			return animation;
		}

		private void ReadTimeline(SkeletonInput input, ExposedList<Timeline> timelines, CurveTimeline1 timeline, float scale)
		{
			float num = input.ReadFloat();
			float num2 = input.ReadFloat() * scale;
			int num3 = 0;
			int num4 = 0;
			int num5 = timeline.FrameCount - 1;
			while (true)
			{
				timeline.SetFrame(num3, num, num2);
				if (num3 == num5)
				{
					break;
				}
				float num6 = input.ReadFloat();
				float num7 = input.ReadFloat() * scale;
				switch (input.ReadUByte())
				{
				case 1:
					timeline.SetStepped(num3);
					break;
				case 2:
					SetBezier(input, timeline, num4++, num3, 0, num, num6, num2, num7, scale);
					break;
				}
				num = num6;
				num2 = num7;
				num3++;
			}
			timelines.Add(timeline);
		}

		private void ReadTimeline(SkeletonInput input, ExposedList<Timeline> timelines, BoneTimeline2 timeline, float scale)
		{
			float num = input.ReadFloat();
			float value = input.ReadFloat() * scale;
			float num2 = input.ReadFloat() * scale;
			int num3 = 0;
			int num4 = 0;
			int num5 = timeline.FrameCount - 1;
			while (true)
			{
				timeline.SetFrame(num3, num, value, num2);
				if (num3 == num5)
				{
					break;
				}
				float num6 = input.ReadFloat();
				float num7 = input.ReadFloat() * scale;
				float num8 = input.ReadFloat() * scale;
				switch (input.ReadUByte())
				{
				case 1:
					timeline.SetStepped(num3);
					break;
				case 2:
					SetBezier(input, timeline, num4++, num3, 0, num, num6, value, num7, scale);
					SetBezier(input, timeline, num4++, num3, 1, num, num6, num2, num8, scale);
					break;
				}
				num = num6;
				value = num7;
				num2 = num8;
				num3++;
			}
			timelines.Add(timeline);
		}

		private int[] ReadDrawOrder(SkeletonInput input, int slotCount)
		{
			int num = input.ReadInt(optimizePositive: true);
			if (num == 0)
			{
				return null;
			}
			int[] array = new int[slotCount];
			for (int num2 = slotCount - 1; num2 >= 0; num2--)
			{
				array[num2] = -1;
			}
			int[] array2 = new int[slotCount - num];
			int num3 = 0;
			int num4 = 0;
			for (int i = 0; i < num; i++)
			{
				int num5 = input.ReadInt(optimizePositive: true);
				while (num3 != num5)
				{
					array2[num4++] = num3++;
				}
				array[num3 + input.ReadInt(optimizePositive: true)] = num3++;
			}
			while (num3 < slotCount)
			{
				array2[num4++] = num3++;
			}
			for (int num6 = slotCount - 1; num6 >= 0; num6--)
			{
				if (array[num6] == -1)
				{
					array[num6] = array2[--num4];
				}
			}
			return array;
		}

		private void SetBezier(SkeletonInput input, CurveTimeline timeline, int bezier, int frame, int value, float time1, float time2, float value1, float value2, float scale)
		{
			timeline.SetBezier(bezier, frame, value, time1, value1, input.ReadFloat(), input.ReadFloat() * scale, input.ReadFloat(), input.ReadFloat() * scale, time2, value2);
		}
	}
}
