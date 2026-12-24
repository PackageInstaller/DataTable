namespace Spine
{
	public class SkeletonJson : SkeletonLoader
	{
		private class LinkedMesh
		{
			internal string source;

			internal string skin;

			internal int slotIndex;

			internal int sourceIndex;

			internal MeshAttachment mesh;

			internal bool inheritTimelines;

			public LinkedMesh(MeshAttachment mesh, string skin, int slotIndex, int sourceIndex, string source, bool inheritTimelines)
			{
				this.mesh = mesh;
				this.skin = skin;
				this.slotIndex = slotIndex;
				this.sourceIndex = sourceIndex;
				this.source = source;
				this.inheritTimelines = inheritTimelines;
			}
		}

		private readonly List<LinkedMesh> linkedMeshes = new List<LinkedMesh>();

		public SkeletonJson(AttachmentLoader attachmentLoader)
			: base(attachmentLoader)
		{
		}

		public SkeletonJson(params Atlas[] atlasArray)
			: base(atlasArray)
		{
		}

		public override SkeletonData ReadSkeletonData(string path)
		{
			using StreamReader reader = new StreamReader(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read));
			SkeletonData skeletonData = ReadSkeletonData(reader);
			skeletonData.name = Path.GetFileNameWithoutExtension(path);
			return skeletonData;
		}

		public SkeletonData ReadSkeletonData(TextReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader", "reader cannot be null.");
			}
			SkeletonData skeletonData = new SkeletonData();
			try
			{
				float num = scale;
				if (!(Json.Deserialize(reader) is Dictionary<string, object> dictionary))
				{
					throw new Exception("Invalid JSON.");
				}
				if (dictionary.ContainsKey("skeleton"))
				{
					Dictionary<string, object> dictionary2 = (Dictionary<string, object>)dictionary["skeleton"];
					skeletonData.hash = (string)dictionary2["hash"];
					skeletonData.version = (string)dictionary2["spine"];
					skeletonData.x = GetFloat(dictionary2, "x", 0f);
					skeletonData.y = GetFloat(dictionary2, "y", 0f);
					skeletonData.width = GetFloat(dictionary2, "width", 0f);
					skeletonData.height = GetFloat(dictionary2, "height", 0f);
					skeletonData.referenceScale = GetFloat(dictionary2, "referenceScale", 100f) * num;
					skeletonData.fps = GetFloat(dictionary2, "fps", 30f);
					skeletonData.imagesPath = GetString(dictionary2, "images", null);
					skeletonData.audioPath = GetString(dictionary2, "audio", null);
				}
				if (dictionary.ContainsKey("bones"))
				{
					foreach (Dictionary<string, object> item in (List<object>)dictionary["bones"])
					{
						BoneData boneData = null;
						if (item.ContainsKey("parent"))
						{
							boneData = skeletonData.FindBone((string)item["parent"]);
							if (boneData == null)
							{
								throw new Exception("Parent bone not found: " + item["parent"]);
							}
						}
						BoneData boneData2 = new BoneData(skeletonData.Bones.Count, (string)item["name"], boneData);
						boneData2.length = GetFloat(item, "length", 0f) * num;
						BonePose setupPose = boneData2.setupPose;
						setupPose.x = GetFloat(item, "x", 0f) * num;
						setupPose.y = GetFloat(item, "y", 0f) * num;
						setupPose.rotation = GetFloat(item, "rotation", 0f);
						setupPose.scaleX = GetFloat(item, "scaleX", 1f);
						setupPose.scaleY = GetFloat(item, "scaleY", 1f);
						setupPose.shearX = GetFloat(item, "shearX", 0f);
						setupPose.shearY = GetFloat(item, "shearY", 0f);
						setupPose.inherit = (Inherit)Enum.Parse(value: GetString(item, "inherit", Inherit.Normal.ToString()), enumType: typeof(Inherit), ignoreCase: true);
						boneData2.skinRequired = GetBoolean(item, "skin", defaultValue: false);
						skeletonData.bones.Add(boneData2);
					}
				}
				if (dictionary.ContainsKey("slots"))
				{
					foreach (Dictionary<string, object> item2 in (List<object>)dictionary["slots"])
					{
						string name = (string)item2["name"];
						string text = (string)item2["bone"];
						BoneData boneData3 = skeletonData.FindBone(text);
						if (boneData3 == null)
						{
							throw new Exception("Slot bone not found: " + text);
						}
						SlotData slotData = new SlotData(skeletonData.Slots.Count, name, boneData3);
						if (item2.ContainsKey("color"))
						{
							string hexString = (string)item2["color"];
							slotData.setupPose.SetColor(ToColor32(hexString));
						}
						if (item2.ContainsKey("dark"))
						{
							string hexString2 = (string)item2["dark"];
							slotData.setupPose.SetDarkColor(ToColor24(hexString2));
						}
						slotData.attachmentName = GetString(item2, "attachment", null);
						if (item2.ContainsKey("blend"))
						{
							slotData.blendMode = (BlendMode)Enum.Parse(typeof(BlendMode), (string)item2["blend"], ignoreCase: true);
						}
						else
						{
							slotData.blendMode = BlendMode.Normal;
						}
						skeletonData.slots.Add(slotData);
					}
				}
				if (dictionary.ContainsKey("constraints"))
				{
					foreach (Dictionary<string, object> item3 in (List<object>)dictionary["constraints"])
					{
						string name2 = (string)item3["name"];
						bool boolean = GetBoolean(item3, "skin", defaultValue: false);
						switch ((string)item3["type"])
						{
						case "ik":
						{
							IkConstraintData ikConstraintData = new IkConstraintData(name2);
							ikConstraintData.skinRequired = boolean;
							if (item3.ContainsKey("bones"))
							{
								foreach (string item4 in (List<object>)item3["bones"])
								{
									BoneData boneData6 = skeletonData.FindBone(item4);
									if (boneData6 == null)
									{
										throw new Exception("IK bone not found: " + item4);
									}
									ikConstraintData.bones.Add(boneData6);
								}
							}
							string text10 = (string)item3["target"];
							ikConstraintData.target = skeletonData.FindBone(text10);
							if (ikConstraintData.target == null)
							{
								throw new Exception("IK target bone not found: " + text10);
							}
							string text11 = GetString(item3, "scaleY", null);
							if (text11 != null)
							{
								ikConstraintData.scaleY = (ScaleYMode)Enum.Parse(typeof(ScaleYMode), text11, ignoreCase: true);
							}
							IkConstraintPose setupPose5 = ikConstraintData.setupPose;
							setupPose5.mix = GetFloat(item3, "mix", 1f);
							setupPose5.softness = GetFloat(item3, "softness", 0f) * num;
							setupPose5.bendDirection = (GetBoolean(item3, "bendPositive", defaultValue: true) ? 1 : (-1));
							setupPose5.compress = GetBoolean(item3, "compress", defaultValue: false);
							setupPose5.stretch = GetBoolean(item3, "stretch", defaultValue: false);
							skeletonData.constraints.Add(ikConstraintData);
							break;
						}
						case "transform":
						{
							TransformConstraintData transformConstraintData = new TransformConstraintData(name2);
							transformConstraintData.skinRequired = boolean;
							if (item3.ContainsKey("bones"))
							{
								foreach (string item5 in (List<object>)item3["bones"])
								{
									BoneData boneData5 = skeletonData.FindBone(item5);
									if (boneData5 == null)
									{
										throw new Exception("Transform constraint bone not found: " + item5);
									}
									transformConstraintData.bones.Add(boneData5);
								}
							}
							string text8 = (string)item3["source"];
							transformConstraintData.source = skeletonData.FindBone(text8);
							if (transformConstraintData.source == null)
							{
								throw new Exception("Transform constraint source bone not found: " + text8);
							}
							transformConstraintData.localSource = GetBoolean(item3, "localSource", defaultValue: false);
							transformConstraintData.localTarget = GetBoolean(item3, "localTarget", defaultValue: false);
							transformConstraintData.additive = GetBoolean(item3, "additive", defaultValue: false);
							transformConstraintData.clamp = GetBoolean(item3, "clamp", defaultValue: false);
							bool flag = false;
							bool flag2 = false;
							bool flag3 = false;
							bool flag4 = false;
							bool flag5 = false;
							bool flag6 = false;
							if (item3.ContainsKey("properties"))
							{
								foreach (KeyValuePair<string, object> item6 in (Dictionary<string, object>)item3["properties"])
								{
									Dictionary<string, object> dictionary6 = (Dictionary<string, object>)item6.Value;
									string key = item6.Key;
									TransformConstraintData.FromProperty fromProperty = FromProperty(key);
									float num3 = PropertyScale(key, num);
									fromProperty.offset = GetFloat(dictionary6, "offset", 0f) * num3;
									if (dictionary6.ContainsKey("to"))
									{
										foreach (KeyValuePair<string, object> item7 in (Dictionary<string, object>)dictionary6["to"])
										{
											Dictionary<string, object> map = (Dictionary<string, object>)item7.Value;
											string key2 = item7.Key;
											float num4 = 1f;
											TransformConstraintData.ToProperty toProperty;
											switch (key2)
											{
											case "rotate":
												flag = true;
												toProperty = new TransformConstraintData.ToRotate();
												break;
											case "x":
												flag2 = true;
												toProperty = new TransformConstraintData.ToX();
												num4 = num;
												break;
											case "y":
												flag3 = true;
												toProperty = new TransformConstraintData.ToY();
												num4 = num;
												break;
											case "scaleX":
												flag4 = true;
												toProperty = new TransformConstraintData.ToScaleX();
												break;
											case "scaleY":
												flag5 = true;
												toProperty = new TransformConstraintData.ToScaleY();
												break;
											case "shearY":
												flag6 = true;
												toProperty = new TransformConstraintData.ToShearY();
												break;
											default:
												throw new Exception("Invalid transform constraint to property: " + key2);
											}
											toProperty.offset = GetFloat(map, "offset", 0f) * num4;
											toProperty.max = GetFloat(map, "max", 1f) * num4;
											toProperty.scale = GetFloat(map, "scale", 1f) * (num4 / num3);
											fromProperty.to.Add(toProperty);
										}
									}
									if (fromProperty.to.Count != 0)
									{
										transformConstraintData.properties.Add(fromProperty);
									}
								}
							}
							transformConstraintData.offsets[0] = GetFloat(item3, "rotation", 0f);
							transformConstraintData.offsets[1] = GetFloat(item3, "x", 0f) * num;
							transformConstraintData.offsets[2] = GetFloat(item3, "y", 0f) * num;
							transformConstraintData.offsets[3] = GetFloat(item3, "scaleX", 0f);
							transformConstraintData.offsets[4] = GetFloat(item3, "scaleY", 0f);
							transformConstraintData.offsets[5] = GetFloat(item3, "shearY", 0f);
							TransformConstraintPose setupPose4 = transformConstraintData.setupPose;
							if (flag)
							{
								setupPose4.mixRotate = GetFloat(item3, "mixRotate", 1f);
							}
							if (flag2)
							{
								setupPose4.mixX = GetFloat(item3, "mixX", 1f);
							}
							if (flag3)
							{
								setupPose4.mixY = GetFloat(item3, "mixY", setupPose4.mixX);
							}
							if (flag4)
							{
								setupPose4.mixScaleX = GetFloat(item3, "mixScaleX", 1f);
							}
							if (flag5)
							{
								setupPose4.mixScaleY = GetFloat(item3, "mixScaleY", setupPose4.mixScaleX);
							}
							if (flag6)
							{
								setupPose4.mixShearY = GetFloat(item3, "mixShearY", 1f);
							}
							skeletonData.constraints.Add(transformConstraintData);
							break;
						}
						case "path":
						{
							PathConstraintData pathConstraintData = new PathConstraintData(name2);
							pathConstraintData.skinRequired = boolean;
							if (item3.ContainsKey("bones"))
							{
								foreach (string item8 in (List<object>)item3["bones"])
								{
									BoneData boneData4 = skeletonData.FindBone(item8);
									if (boneData4 == null)
									{
										throw new Exception("Path bone not found: " + item8);
									}
									pathConstraintData.bones.Add(boneData4);
								}
							}
							string text6 = (string)item3["slot"];
							pathConstraintData.slot = skeletonData.FindSlot(text6);
							if (pathConstraintData.slot == null)
							{
								throw new Exception("Path slot not found: " + text6);
							}
							pathConstraintData.positionMode = (PositionMode)Enum.Parse(typeof(PositionMode), GetString(item3, "positionMode", "percent"), ignoreCase: true);
							pathConstraintData.spacingMode = (SpacingMode)Enum.Parse(typeof(SpacingMode), GetString(item3, "spacingMode", "length"), ignoreCase: true);
							pathConstraintData.rotateMode = (RotateMode)Enum.Parse(typeof(RotateMode), GetString(item3, "rotateMode", "tangent"), ignoreCase: true);
							pathConstraintData.offsetRotation = GetFloat(item3, "rotation", 0f);
							PathConstraintPose setupPose3 = pathConstraintData.setupPose;
							setupPose3.position = GetFloat(item3, "position", 0f);
							if (pathConstraintData.positionMode == PositionMode.Fixed)
							{
								setupPose3.position *= num;
							}
							setupPose3.spacing = GetFloat(item3, "spacing", 0f);
							if (pathConstraintData.spacingMode == SpacingMode.Length || pathConstraintData.spacingMode == SpacingMode.Fixed)
							{
								setupPose3.spacing *= num;
							}
							setupPose3.mixRotate = GetFloat(item3, "mixRotate", 1f);
							setupPose3.mixX = GetFloat(item3, "mixX", 1f);
							setupPose3.mixY = GetFloat(item3, "mixY", setupPose3.mixX);
							skeletonData.constraints.Add(pathConstraintData);
							break;
						}
						case "physics":
						{
							PhysicsConstraintData physicsConstraintData = new PhysicsConstraintData(name2);
							physicsConstraintData.skinRequired = boolean;
							string text3 = (string)item3["bone"];
							physicsConstraintData.bone = skeletonData.FindBone(text3);
							if (physicsConstraintData.bone == null)
							{
								throw new Exception("Physics bone not found: " + text3);
							}
							physicsConstraintData.x = GetFloat(item3, "x", 0f);
							physicsConstraintData.y = GetFloat(item3, "y", 0f);
							physicsConstraintData.rotate = GetFloat(item3, "rotate", 0f);
							physicsConstraintData.scaleX = GetFloat(item3, "scaleX", 0f);
							string text4 = GetString(item3, "scaleY", null);
							if (text4 != null)
							{
								physicsConstraintData.scaleYMode = (ScaleYMode)Enum.Parse(typeof(ScaleYMode), text4, ignoreCase: true);
							}
							physicsConstraintData.shearX = GetFloat(item3, "shearX", 0f);
							physicsConstraintData.limit = GetFloat(item3, "limit", 5000f) * num;
							physicsConstraintData.step = 1f / (float)GetInt(item3, "fps", 60);
							PhysicsConstraintPose setupPose2 = physicsConstraintData.setupPose;
							setupPose2.inertia = GetFloat(item3, "inertia", 0.5f);
							setupPose2.strength = GetFloat(item3, "strength", 100f);
							setupPose2.damping = GetFloat(item3, "damping", 0.85f);
							setupPose2.massInverse = 1f / GetFloat(item3, "mass", 1f);
							setupPose2.wind = GetFloat(item3, "wind", 0f);
							setupPose2.gravity = GetFloat(item3, "gravity", 0f);
							setupPose2.mix = GetFloat(item3, "mix", 1f);
							physicsConstraintData.inertiaGlobal = GetBoolean(item3, "inertiaGlobal", defaultValue: false);
							physicsConstraintData.strengthGlobal = GetBoolean(item3, "strengthGlobal", defaultValue: false);
							physicsConstraintData.dampingGlobal = GetBoolean(item3, "dampingGlobal", defaultValue: false);
							physicsConstraintData.massGlobal = GetBoolean(item3, "massGlobal", defaultValue: false);
							physicsConstraintData.windGlobal = GetBoolean(item3, "windGlobal", defaultValue: false);
							physicsConstraintData.gravityGlobal = GetBoolean(item3, "gravityGlobal", defaultValue: false);
							physicsConstraintData.mixGlobal = GetBoolean(item3, "mixGlobal", defaultValue: false);
							skeletonData.constraints.Add(physicsConstraintData);
							break;
						}
						case "slider":
						{
							SliderData sliderData = new SliderData(name2);
							sliderData.skinRequired = boolean;
							sliderData.additive = GetBoolean(item3, "additive", defaultValue: false);
							sliderData.loop = GetBoolean(item3, "loop", defaultValue: false);
							sliderData.setupPose.mix = GetFloat(item3, "mix", 1f);
							string text2 = GetString(item3, "bone", null);
							if (text2 != null)
							{
								sliderData.bone = skeletonData.FindBone(text2);
								if (sliderData.bone == null)
								{
									throw new Exception("Slider bone not found: " + text2);
								}
								string type = (string)item3["property"];
								sliderData.property = FromProperty(type);
								float num2 = PropertyScale(type, num);
								sliderData.property.offset = GetFloat(item3, "from", 0f) * num2;
								sliderData.offset = GetFloat(item3, "to", 0f);
								sliderData.scale = GetFloat(item3, "scale", 1f) / num2;
								sliderData.local = GetBoolean(item3, "local", defaultValue: false);
							}
							else
							{
								sliderData.setupPose.time = GetFloat(item3, "time", 0f);
							}
							skeletonData.constraints.Add(sliderData);
							break;
						}
						}
					}
				}
				if (dictionary.ContainsKey("skins"))
				{
					foreach (Dictionary<string, object> item9 in (List<object>)dictionary["skins"])
					{
						Skin skin = new Skin((string)item9["name"]);
						if (item9.ContainsKey("bones"))
						{
							foreach (string item10 in (List<object>)item9["bones"])
							{
								BoneData boneData7 = skeletonData.FindBone(item10);
								if (boneData7 == null)
								{
									throw new Exception("Skin bone not found: " + item10);
								}
								skin.bones.Add(boneData7);
							}
						}
						skin.bones.TrimExcess();
						if (item9.ContainsKey("ik"))
						{
							foreach (string item11 in (List<object>)item9["ik"])
							{
								IkConstraintData ikConstraintData2 = skeletonData.FindConstraint<IkConstraintData>(item11);
								if (ikConstraintData2 == null)
								{
									throw new Exception("Skin IK constraint not found: " + item11);
								}
								skin.constraints.Add(ikConstraintData2);
							}
						}
						if (item9.ContainsKey("transform"))
						{
							foreach (string item12 in (List<object>)item9["transform"])
							{
								TransformConstraintData transformConstraintData2 = skeletonData.FindConstraint<TransformConstraintData>(item12);
								if (transformConstraintData2 == null)
								{
									throw new Exception("Skin transform constraint not found: " + item12);
								}
								skin.constraints.Add(transformConstraintData2);
							}
						}
						if (item9.ContainsKey("path"))
						{
							foreach (string item13 in (List<object>)item9["path"])
							{
								PathConstraintData pathConstraintData2 = skeletonData.FindConstraint<PathConstraintData>(item13);
								if (pathConstraintData2 == null)
								{
									throw new Exception("Skin path constraint not found: " + item13);
								}
								skin.constraints.Add(pathConstraintData2);
							}
						}
						if (item9.ContainsKey("physics"))
						{
							foreach (string item14 in (List<object>)item9["physics"])
							{
								PhysicsConstraintData physicsConstraintData2 = skeletonData.FindConstraint<PhysicsConstraintData>(item14);
								if (physicsConstraintData2 == null)
								{
									throw new Exception("Skin physics constraint not found: " + item14);
								}
								skin.constraints.Add(physicsConstraintData2);
							}
						}
						if (item9.ContainsKey("slider"))
						{
							foreach (string item15 in (List<object>)item9["slider"])
							{
								SliderData sliderData2 = skeletonData.FindConstraint<SliderData>(item15);
								if (sliderData2 == null)
								{
									throw new Exception("Skin slider not found: " + item15);
								}
								skin.constraints.Add(sliderData2);
							}
						}
						skin.constraints.TrimExcess();
						if (item9.ContainsKey("attachments"))
						{
							foreach (KeyValuePair<string, object> item16 in (Dictionary<string, object>)item9["attachments"])
							{
								int index = (skeletonData.FindSlot(item16.Key) ?? throw new Exception("Skin slot not found: " + item16.Key)).Index;
								foreach (KeyValuePair<string, object> item17 in (Dictionary<string, object>)item16.Value)
								{
									try
									{
										Attachment attachment = ReadAttachment((Dictionary<string, object>)item17.Value, skin, index, item17.Key, skeletonData);
										if (attachment != null)
										{
											skin.SetAttachment(index, item17.Key, attachment);
										}
									}
									catch (Exception innerException)
									{
										throw new Exception("Error reading attachment: " + item17.Key + ", skin: " + skin, innerException);
									}
								}
							}
						}
						skeletonData.skins.Add(skin);
						if (skin.name == "default")
						{
							skeletonData.defaultSkin = skin;
						}
					}
				}
				int i = 0;
				for (int count = linkedMeshes.Count; i < count; i++)
				{
					LinkedMesh linkedMesh = linkedMeshes[i];
					Attachment attachment2 = (((linkedMesh.skin == null) ? skeletonData.defaultSkin : skeletonData.FindSkin(linkedMesh.skin)) ?? throw new Exception("Slot not found: " + linkedMesh.skin)).GetAttachment(linkedMesh.sourceIndex, linkedMesh.source);
					if (attachment2 == null)
					{
						throw new Exception("Source mesh not found: " + linkedMesh.source);
					}
					linkedMesh.mesh.TimelineAttachment = (linkedMesh.inheritTimelines ? attachment2 : linkedMesh.mesh);
					linkedMesh.mesh.SourceMesh = (MeshAttachment)attachment2;
					linkedMesh.mesh.UpdateSequence();
					if (!linkedMesh.inheritTimelines || linkedMesh.slotIndex == linkedMesh.sourceIndex)
					{
						continue;
					}
					int[] timelineSlots = attachment2.TimelineSlots;
					int[] array = timelineSlots;
					int num5 = 0;
					while (true)
					{
						if (num5 < array.Length)
						{
							if (array[num5] == linkedMesh.slotIndex)
							{
								break;
							}
							num5++;
							continue;
						}
						int[] array2 = new int[timelineSlots.Length + 1];
						Array.Copy(timelineSlots, array2, timelineSlots.Length);
						array2[timelineSlots.Length] = linkedMesh.slotIndex;
						attachment2.TimelineSlots = array2;
						break;
					}
				}
				linkedMeshes.Clear();
				if (dictionary.ContainsKey("events"))
				{
					foreach (KeyValuePair<string, object> item18 in (Dictionary<string, object>)dictionary["events"])
					{
						Dictionary<string, object> map2 = (Dictionary<string, object>)item18.Value;
						EventData eventData = new EventData(item18.Key);
						Event setupPose6 = eventData.setupPose;
						setupPose6.intValue = GetInt(map2, "int", 0);
						setupPose6.floatValue = GetFloat(map2, "float", 0f);
						setupPose6.stringValue = GetString(map2, "string", string.Empty);
						eventData.AudioPath = GetString(map2, "audio", null);
						if (eventData.AudioPath != null)
						{
							setupPose6.volume = GetFloat(map2, "volume", 1f);
							setupPose6.balance = GetFloat(map2, "balance", 0f);
						}
						skeletonData.events.Add(eventData);
					}
				}
				if (dictionary.ContainsKey("animations"))
				{
					foreach (KeyValuePair<string, object> item19 in (Dictionary<string, object>)dictionary["animations"])
					{
						try
						{
							ReadAnimation((Dictionary<string, object>)item19.Value, item19.Key, skeletonData);
						}
						catch (Exception ex)
						{
							throw new Exception("Error reading animation: " + item19.Key + "\n" + ex.Message, ex);
						}
					}
				}
				if (dictionary.ContainsKey("constraints"))
				{
					foreach (Dictionary<string, object> item20 in (List<object>)dictionary["constraints"])
					{
						if (GetString(item20, "type", string.Empty) == "slider")
						{
							SliderData sliderData3 = skeletonData.FindConstraint<SliderData>((string)item20["name"]);
							string text18 = (string)item20["animation"];
							sliderData3.animation = skeletonData.FindAnimation(text18);
							if (sliderData3.animation == null)
							{
								throw new Exception("Slider animation not found: " + text18);
							}
						}
					}
				}
				skeletonData.bones.TrimExcess();
				skeletonData.slots.TrimExcess();
				skeletonData.skins.TrimExcess();
				skeletonData.events.TrimExcess();
				skeletonData.animations.TrimExcess();
				skeletonData.constraints.TrimExcess();
				return skeletonData;
			}
			catch (Exception innerException2)
			{
				if (skeletonData.version != null)
				{
					throw new SerializationException("Error reading JSON skeleton data, version: " + skeletonData.version, innerException2);
				}
				throw new SerializationException("Error JSON skeleton data.", innerException2);
			}
		}

		private TransformConstraintData.FromProperty FromProperty(string type)
		{
			return type switch
			{
				"rotate" => (TransformConstraintData.FromProperty)new TransformConstraintData.FromRotate(), 
				"x" => new TransformConstraintData.FromX(), 
				"y" => new TransformConstraintData.FromY(), 
				"scaleX" => new TransformConstraintData.FromScaleX(), 
				"scaleY" => new TransformConstraintData.FromScaleY(), 
				"shearY" => new TransformConstraintData.FromShearY(), 
				_ => throw new Exception("Invalid from property: " + type), 
			};
		}

		private float PropertyScale(string type, float scale)
		{
			if (type == "x" || type == "y")
			{
				return scale;
			}
			return 1f;
		}

		private Attachment ReadAttachment(Dictionary<string, object> map, Skin skin, int slotIndex, string placeholder, SkeletonData skeletonData)
		{
			float num = scale;
			string text = GetString(map, "name", placeholder);
			string value = GetString(map, "type", "region");
			switch ((AttachmentType)Enum.Parse(typeof(AttachmentType), value, ignoreCase: true))
			{
			case AttachmentType.Region:
			{
				string path2 = GetString(map, "path", text);
				map.TryGetValue("sequence", out var value3);
				Sequence sequence2 = ReadSequence(value3);
				RegionAttachment regionAttachment = attachmentLoader.NewRegionAttachment(skin, placeholder, text, path2, sequence2);
				if (regionAttachment == null)
				{
					return null;
				}
				regionAttachment.Path = path2;
				regionAttachment.x = GetFloat(map, "x", 0f) * num;
				regionAttachment.y = GetFloat(map, "y", 0f) * num;
				regionAttachment.scaleX = GetFloat(map, "scaleX", 1f);
				regionAttachment.scaleY = GetFloat(map, "scaleY", 1f);
				regionAttachment.rotation = GetFloat(map, "rotation", 0f);
				regionAttachment.width = GetFloat(map, "width") * num;
				regionAttachment.height = GetFloat(map, "height") * num;
				if (map.ContainsKey("color"))
				{
					string hexString2 = (string)map["color"];
					regionAttachment.SetColor(ToColor32(hexString2));
				}
				regionAttachment.UpdateSequence();
				return regionAttachment;
			}
			case AttachmentType.Boundingbox:
			{
				BoundingBoxAttachment boundingBoxAttachment = attachmentLoader.NewBoundingBoxAttachment(skin, placeholder, text);
				if (boundingBoxAttachment == null)
				{
					return null;
				}
				ReadVertices(map, boundingBoxAttachment, GetInt(map, "vertexCount", 0) << 1);
				return boundingBoxAttachment;
			}
			case AttachmentType.Mesh:
			case AttachmentType.Linkedmesh:
			{
				string path = GetString(map, "path", text);
				map.TryGetValue("sequence", out var value2);
				Sequence sequence = ReadSequence(value2);
				MeshAttachment meshAttachment = attachmentLoader.NewMeshAttachment(skin, placeholder, text, path, sequence);
				if (meshAttachment == null)
				{
					return null;
				}
				meshAttachment.Path = path;
				if (map.ContainsKey("color"))
				{
					string hexString = (string)map["color"];
					meshAttachment.SetColor(ToColor32(hexString, 0));
				}
				meshAttachment.Width = GetFloat(map, "width", 0f) * num;
				meshAttachment.Height = GetFloat(map, "height", 0f) * num;
				string text3 = GetString(map, "source", null);
				if (text3 != null)
				{
					int sourceIndex = slotIndex;
					string text4 = GetString(map, "slot", null);
					if (text4 != null)
					{
						sourceIndex = (skeletonData.FindSlot(text4) ?? throw new SerializationException("Source mesh slot not found: " + text4)).index;
					}
					linkedMeshes.Add(new LinkedMesh(meshAttachment, GetString(map, "skin", null), slotIndex, sourceIndex, text3, GetBoolean(map, "timelines", defaultValue: true)));
					return meshAttachment;
				}
				float[] floatArray = GetFloatArray(map, "uvs", 1f);
				ReadVertices(map, meshAttachment, floatArray.Length);
				meshAttachment.triangles = GetIntArray(map, "triangles");
				meshAttachment.regionUVs = floatArray;
				if (map.ContainsKey("hull"))
				{
					meshAttachment.HullLength = GetInt(map, "hull", 0) << 1;
				}
				if (map.ContainsKey("edges"))
				{
					meshAttachment.Edges = GetIntArray(map, "edges");
				}
				meshAttachment.UpdateSequence();
				return meshAttachment;
			}
			case AttachmentType.Path:
			{
				PathAttachment pathAttachment = attachmentLoader.NewPathAttachment(skin, placeholder, text);
				if (pathAttachment == null)
				{
					return null;
				}
				pathAttachment.closed = GetBoolean(map, "closed", defaultValue: false);
				pathAttachment.constantSpeed = GetBoolean(map, "constantSpeed", defaultValue: true);
				int num2 = GetInt(map, "vertexCount", 0);
				ReadVertices(map, pathAttachment, num2 << 1);
				pathAttachment.lengths = GetFloatArray(map, "lengths", num);
				return pathAttachment;
			}
			case AttachmentType.Point:
			{
				PointAttachment pointAttachment = attachmentLoader.NewPointAttachment(skin, placeholder, text);
				if (pointAttachment == null)
				{
					return null;
				}
				pointAttachment.x = GetFloat(map, "x", 0f) * num;
				pointAttachment.y = GetFloat(map, "y", 0f) * num;
				pointAttachment.rotation = GetFloat(map, "rotation", 0f);
				return pointAttachment;
			}
			case AttachmentType.Clipping:
			{
				ClippingAttachment clippingAttachment = attachmentLoader.NewClippingAttachment(skin, placeholder, text);
				if (clippingAttachment == null)
				{
					return null;
				}
				string text2 = GetString(map, "end", null);
				if (text2 != null)
				{
					SlotData slotData = skeletonData.FindSlot(text2);
					if (slotData == null)
					{
						throw new Exception("Clipping end slot not found: " + text2);
					}
					clippingAttachment.EndSlot = slotData;
				}
				clippingAttachment.Convex = GetBoolean(map, "convex", defaultValue: false);
				clippingAttachment.Inverse = GetBoolean(map, "inverse", defaultValue: false);
				ReadVertices(map, clippingAttachment, GetInt(map, "vertexCount", 0) << 1);
				return clippingAttachment;
			}
			default:
				return null;
			}
		}

		public static Sequence ReadSequence(object sequenceJson)
		{
			if (!(sequenceJson is Dictionary<string, object> map))
			{
				return new Sequence(1, pathSuffix: false);
			}
			return new Sequence(GetInt(map, "count"), pathSuffix: true)
			{
				start = GetInt(map, "start", 1),
				digits = GetInt(map, "digits", 0),
				setupIndex = GetInt(map, "setup", 0)
			};
		}

		private void ReadVertices(Dictionary<string, object> map, VertexAttachment attachment, int verticesLength)
		{
			attachment.WorldVerticesLength = verticesLength;
			float[] floatArray = GetFloatArray(map, "vertices", 1f);
			float num = Scale;
			if (verticesLength == floatArray.Length)
			{
				if (num != 1f)
				{
					int i = 0;
					for (int num2 = floatArray.Length; i < num2; i++)
					{
						floatArray[i] *= num;
					}
				}
				attachment.vertices = floatArray;
				return;
			}
			ExposedList<float> exposedList = new ExposedList<float>(verticesLength * 3 * 3);
			ExposedList<int> exposedList2 = new ExposedList<int>(verticesLength * 3);
			int j = 0;
			int num3 = floatArray.Length;
			while (j < num3)
			{
				int num4 = (int)floatArray[j++];
				exposedList2.Add(num4);
				for (int num5 = j + (num4 << 2); j < num5; j += 4)
				{
					exposedList2.Add((int)floatArray[j]);
					exposedList.Add(floatArray[j + 1] * num);
					exposedList.Add(floatArray[j + 2] * num);
					exposedList.Add(floatArray[j + 3]);
				}
			}
			attachment.bones = exposedList2.ToArray();
			attachment.vertices = exposedList.ToArray();
		}

		private void ReadAnimation(Dictionary<string, object> map, string name, SkeletonData skeletonData)
		{
			float num = scale;
			ExposedList<Timeline> timelines = new ExposedList<Timeline>();
			if (map.ContainsKey("slots"))
			{
				foreach (KeyValuePair<string, object> item in (Dictionary<string, object>)map["slots"])
				{
					string key = item.Key;
					SlotData slotData = skeletonData.FindSlot(key);
					if (slotData == null)
					{
						throw new SerializationException("Slot not found: " + key);
					}
					int index = slotData.Index;
					foreach (KeyValuePair<string, object> item2 in (Dictionary<string, object>)item.Value)
					{
						List<object> list = (List<object>)item2.Value;
						int count = list.Count;
						if (count == 0)
						{
							continue;
						}
						switch (item2.Key)
						{
						case "attachment":
						{
							AttachmentTimeline attachmentTimeline = new AttachmentTimeline(count, slotData.Index);
							int num58 = 0;
							foreach (Dictionary<string, object> item3 in list)
							{
								attachmentTimeline.SetFrame(num58++, GetFloat(item3, "time", 0f), GetString(item3, "name", null));
							}
							timelines.Add(attachmentTimeline);
							break;
						}
						case "rgba":
						{
							RGBATimeline rGBATimeline = new RGBATimeline(count, count << 2, index);
							List<object>.Enumerator enumerator6 = list.GetEnumerator();
							enumerator6.MoveNext();
							Dictionary<string, object> dictionary7 = (Dictionary<string, object>)enumerator6.Current;
							float num46 = GetFloat(dictionary7, "time", 0f);
							string hexString11 = (string)dictionary7["color"];
							float num47 = ToColor(hexString11, 0);
							float num48 = ToColor(hexString11, 1);
							float num49 = ToColor(hexString11, 2);
							float num50 = ToColor(hexString11, 3);
							int num51 = 0;
							int num52 = 0;
							while (true)
							{
								rGBATimeline.SetFrame(num51, num46, num47, num48, num49, num50);
								if (!enumerator6.MoveNext())
								{
									break;
								}
								Dictionary<string, object> dictionary8 = (Dictionary<string, object>)enumerator6.Current;
								float num53 = GetFloat(dictionary8, "time", 0f);
								string hexString12 = (string)dictionary8["color"];
								float num54 = ToColor(hexString12, 0);
								float num55 = ToColor(hexString12, 1);
								float num56 = ToColor(hexString12, 2);
								float num57 = ToColor(hexString12, 3);
								if (dictionary7.ContainsKey("curve"))
								{
									object curve4 = dictionary7["curve"];
									num52 = ReadCurve(curve4, rGBATimeline, num52, num51, 0, num46, num53, num47, num54, 1f);
									num52 = ReadCurve(curve4, rGBATimeline, num52, num51, 1, num46, num53, num48, num55, 1f);
									num52 = ReadCurve(curve4, rGBATimeline, num52, num51, 2, num46, num53, num49, num56, 1f);
									num52 = ReadCurve(curve4, rGBATimeline, num52, num51, 3, num46, num53, num50, num57, 1f);
								}
								num46 = num53;
								num47 = num54;
								num48 = num55;
								num49 = num56;
								num50 = num57;
								dictionary7 = dictionary8;
								num51++;
							}
							rGBATimeline.Shrink(num52);
							timelines.Add(rGBATimeline);
							break;
						}
						case "rgb":
						{
							RGBTimeline rGBTimeline = new RGBTimeline(count, count * 3, index);
							List<object>.Enumerator enumerator4 = list.GetEnumerator();
							enumerator4.MoveNext();
							Dictionary<string, object> dictionary3 = (Dictionary<string, object>)enumerator4.Current;
							float num18 = GetFloat(dictionary3, "time", 0f);
							string hexString5 = (string)dictionary3["color"];
							float num19 = ToColor(hexString5, 0, 6);
							float num20 = ToColor(hexString5, 1, 6);
							float num21 = ToColor(hexString5, 2, 6);
							int num22 = 0;
							int num23 = 0;
							while (true)
							{
								rGBTimeline.SetFrame(num22, num18, num19, num20, num21);
								if (!enumerator4.MoveNext())
								{
									break;
								}
								Dictionary<string, object> dictionary4 = (Dictionary<string, object>)enumerator4.Current;
								float num24 = GetFloat(dictionary4, "time", 0f);
								string hexString6 = (string)dictionary4["color"];
								float num25 = ToColor(hexString6, 0, 6);
								float num26 = ToColor(hexString6, 1, 6);
								float num27 = ToColor(hexString6, 2, 6);
								if (dictionary3.ContainsKey("curve"))
								{
									object curve2 = dictionary3["curve"];
									num23 = ReadCurve(curve2, rGBTimeline, num23, num22, 0, num18, num24, num19, num25, 1f);
									num23 = ReadCurve(curve2, rGBTimeline, num23, num22, 1, num18, num24, num20, num26, 1f);
									num23 = ReadCurve(curve2, rGBTimeline, num23, num22, 2, num18, num24, num21, num27, 1f);
								}
								num18 = num24;
								num19 = num25;
								num20 = num26;
								num21 = num27;
								dictionary3 = dictionary4;
								num22++;
							}
							rGBTimeline.Shrink(num23);
							timelines.Add(rGBTimeline);
							break;
						}
						case "alpha":
						{
							List<object>.Enumerator keyMapEnumerator = list.GetEnumerator();
							keyMapEnumerator.MoveNext();
							ReadTimeline(ref timelines, ref keyMapEnumerator, new AlphaTimeline(count, count, index), 0f, 1f);
							break;
						}
						case "rgba2":
						{
							RGBA2Timeline rGBA2Timeline = new RGBA2Timeline(count, count * 7, index);
							List<object>.Enumerator enumerator5 = list.GetEnumerator();
							enumerator5.MoveNext();
							Dictionary<string, object> dictionary5 = (Dictionary<string, object>)enumerator5.Current;
							float num28 = GetFloat(dictionary5, "time", 0f);
							string hexString7 = (string)dictionary5["light"];
							float num29 = ToColor(hexString7, 0);
							float num30 = ToColor(hexString7, 1);
							float num31 = ToColor(hexString7, 2);
							float num32 = ToColor(hexString7, 3);
							string hexString8 = (string)dictionary5["dark"];
							float num33 = ToColor(hexString8, 0, 6);
							float num34 = ToColor(hexString8, 1, 6);
							float num35 = ToColor(hexString8, 2, 6);
							int num36 = 0;
							int num37 = 0;
							while (true)
							{
								rGBA2Timeline.SetFrame(num36, num28, num29, num30, num31, num32, num33, num34, num35);
								if (!enumerator5.MoveNext())
								{
									break;
								}
								Dictionary<string, object> dictionary6 = (Dictionary<string, object>)enumerator5.Current;
								float num38 = GetFloat(dictionary6, "time", 0f);
								string hexString9 = (string)dictionary6["light"];
								float num39 = ToColor(hexString9, 0);
								float num40 = ToColor(hexString9, 1);
								float num41 = ToColor(hexString9, 2);
								float num42 = ToColor(hexString9, 3);
								string hexString10 = (string)dictionary6["dark"];
								float num43 = ToColor(hexString10, 0, 6);
								float num44 = ToColor(hexString10, 1, 6);
								float num45 = ToColor(hexString10, 2, 6);
								if (dictionary5.ContainsKey("curve"))
								{
									object curve3 = dictionary5["curve"];
									num37 = ReadCurve(curve3, rGBA2Timeline, num37, num36, 0, num28, num38, num29, num39, 1f);
									num37 = ReadCurve(curve3, rGBA2Timeline, num37, num36, 1, num28, num38, num30, num40, 1f);
									num37 = ReadCurve(curve3, rGBA2Timeline, num37, num36, 2, num28, num38, num31, num41, 1f);
									num37 = ReadCurve(curve3, rGBA2Timeline, num37, num36, 3, num28, num38, num32, num42, 1f);
									num37 = ReadCurve(curve3, rGBA2Timeline, num37, num36, 4, num28, num38, num33, num43, 1f);
									num37 = ReadCurve(curve3, rGBA2Timeline, num37, num36, 5, num28, num38, num34, num44, 1f);
									num37 = ReadCurve(curve3, rGBA2Timeline, num37, num36, 6, num28, num38, num35, num45, 1f);
								}
								num28 = num38;
								num29 = num39;
								num30 = num40;
								num31 = num41;
								num32 = num42;
								num33 = num43;
								num34 = num44;
								num35 = num45;
								dictionary5 = dictionary6;
								num36++;
							}
							rGBA2Timeline.Shrink(num37);
							timelines.Add(rGBA2Timeline);
							break;
						}
						case "rgb2":
						{
							RGB2Timeline rGB2Timeline = new RGB2Timeline(count, count * 6, index);
							List<object>.Enumerator enumerator3 = list.GetEnumerator();
							enumerator3.MoveNext();
							Dictionary<string, object> dictionary = (Dictionary<string, object>)enumerator3.Current;
							float num2 = GetFloat(dictionary, "time", 0f);
							string hexString = (string)dictionary["light"];
							float num3 = ToColor(hexString, 0, 6);
							float num4 = ToColor(hexString, 1, 6);
							float num5 = ToColor(hexString, 2, 6);
							string hexString2 = (string)dictionary["dark"];
							float num6 = ToColor(hexString2, 0, 6);
							float num7 = ToColor(hexString2, 1, 6);
							float num8 = ToColor(hexString2, 2, 6);
							int num9 = 0;
							int num10 = 0;
							while (true)
							{
								rGB2Timeline.SetFrame(num9, num2, num3, num4, num5, num6, num7, num8);
								if (!enumerator3.MoveNext())
								{
									break;
								}
								Dictionary<string, object> dictionary2 = (Dictionary<string, object>)enumerator3.Current;
								float num11 = GetFloat(dictionary2, "time", 0f);
								string hexString3 = (string)dictionary2["light"];
								float num12 = ToColor(hexString3, 0, 6);
								float num13 = ToColor(hexString3, 1, 6);
								float num14 = ToColor(hexString3, 2, 6);
								string hexString4 = (string)dictionary2["dark"];
								float num15 = ToColor(hexString4, 0, 6);
								float num16 = ToColor(hexString4, 1, 6);
								float num17 = ToColor(hexString4, 2, 6);
								if (dictionary.ContainsKey("curve"))
								{
									object curve = dictionary["curve"];
									num10 = ReadCurve(curve, rGB2Timeline, num10, num9, 0, num2, num11, num3, num12, 1f);
									num10 = ReadCurve(curve, rGB2Timeline, num10, num9, 1, num2, num11, num4, num13, 1f);
									num10 = ReadCurve(curve, rGB2Timeline, num10, num9, 2, num2, num11, num5, num14, 1f);
									num10 = ReadCurve(curve, rGB2Timeline, num10, num9, 3, num2, num11, num6, num15, 1f);
									num10 = ReadCurve(curve, rGB2Timeline, num10, num9, 4, num2, num11, num7, num16, 1f);
									num10 = ReadCurve(curve, rGB2Timeline, num10, num9, 5, num2, num11, num8, num17, 1f);
								}
								num2 = num11;
								num3 = num12;
								num4 = num13;
								num5 = num14;
								num6 = num15;
								num7 = num16;
								num8 = num17;
								dictionary = dictionary2;
								num9++;
							}
							rGB2Timeline.Shrink(num10);
							timelines.Add(rGB2Timeline);
							break;
						}
						}
					}
				}
			}
			ExposedList<int> exposedList = null;
			if (!map.ContainsKey("bones"))
			{
				exposedList = new ExposedList<int>(0);
			}
			else
			{
				exposedList = new ExposedList<int>(((Dictionary<string, object>)map["bones"]).Count);
				foreach (KeyValuePair<string, object> item4 in (Dictionary<string, object>)map["bones"])
				{
					string key2 = item4.Key;
					BoneData boneData = skeletonData.FindBone(key2);
					if (boneData == null)
					{
						throw new Exception("Bone not found: " + key2);
					}
					exposedList.Add(boneData.index);
					foreach (KeyValuePair<string, object> item5 in (Dictionary<string, object>)item4.Value)
					{
						List<object> list2 = (List<object>)item5.Value;
						List<object>.Enumerator keyMapEnumerator2 = list2.GetEnumerator();
						if (!keyMapEnumerator2.MoveNext())
						{
							continue;
						}
						int count2 = list2.Count;
						switch (item5.Key)
						{
						case "rotate":
							ReadTimeline(ref timelines, ref keyMapEnumerator2, new RotateTimeline(count2, count2, boneData.index), 0f, 1f);
							break;
						case "translate":
							ReadTimeline(ref timelines, ref keyMapEnumerator2, new TranslateTimeline(count2, count2 << 1, boneData.index), "x", "y", 0f, num);
							break;
						case "translatex":
							ReadTimeline(ref timelines, ref keyMapEnumerator2, new TranslateXTimeline(count2, count2, boneData.index), 0f, num);
							break;
						case "translatey":
							ReadTimeline(ref timelines, ref keyMapEnumerator2, new TranslateYTimeline(count2, count2, boneData.index), 0f, num);
							break;
						case "scale":
							ReadTimeline(ref timelines, ref keyMapEnumerator2, new ScaleTimeline(count2, count2 << 1, boneData.index), "x", "y", 1f, 1f);
							break;
						case "scalex":
							ReadTimeline(ref timelines, ref keyMapEnumerator2, new ScaleXTimeline(count2, count2, boneData.index), 1f, 1f);
							break;
						case "scaley":
							ReadTimeline(ref timelines, ref keyMapEnumerator2, new ScaleYTimeline(count2, count2, boneData.index), 1f, 1f);
							break;
						case "shear":
							ReadTimeline(ref timelines, ref keyMapEnumerator2, new ShearTimeline(count2, count2 << 1, boneData.index), "x", "y", 0f, 1f);
							break;
						case "shearx":
							ReadTimeline(ref timelines, ref keyMapEnumerator2, new ShearXTimeline(count2, count2, boneData.index), 0f, 1f);
							break;
						case "sheary":
							ReadTimeline(ref timelines, ref keyMapEnumerator2, new ShearYTimeline(count2, count2, boneData.index), 0f, 1f);
							break;
						case "inherit":
						{
							InheritTimeline inheritTimeline = new InheritTimeline(count2, boneData.index);
							int num59 = 0;
							while (true)
							{
								Dictionary<string, object> map3 = (Dictionary<string, object>)keyMapEnumerator2.Current;
								float time = GetFloat(map3, "time", 0f);
								Inherit inherit = (Inherit)Enum.Parse(typeof(Inherit), GetString(map3, "inherit", Inherit.Normal.ToString()), ignoreCase: true);
								inheritTimeline.SetFrame(num59, time, inherit);
								if (!keyMapEnumerator2.MoveNext())
								{
									break;
								}
								num59++;
							}
							timelines.Add(inheritTimeline);
							break;
						}
						}
					}
				}
			}
			if (map.ContainsKey("ik"))
			{
				foreach (KeyValuePair<string, object> item6 in (Dictionary<string, object>)map["ik"])
				{
					List<object> list3 = (List<object>)item6.Value;
					List<object>.Enumerator enumerator8 = list3.GetEnumerator();
					if (!enumerator8.MoveNext())
					{
						continue;
					}
					Dictionary<string, object> dictionary9 = (Dictionary<string, object>)enumerator8.Current;
					IkConstraintData ikConstraintData = skeletonData.FindConstraint<IkConstraintData>(item6.Key);
					if (ikConstraintData == null)
					{
						throw new SerializationException("IK constraint not found: " + item6.Key);
					}
					IkConstraintTimeline ikConstraintTimeline = new IkConstraintTimeline(list3.Count, list3.Count << 1, skeletonData.constraints.IndexOf(ikConstraintData));
					float num60 = GetFloat(dictionary9, "time", 0f);
					float num61 = GetFloat(dictionary9, "mix", 1f);
					float num62 = GetFloat(dictionary9, "softness", 0f) * num;
					int num63 = 0;
					int num64 = 0;
					while (true)
					{
						ikConstraintTimeline.SetFrame(num63, num60, num61, num62, GetBoolean(dictionary9, "bendPositive", defaultValue: true) ? 1 : (-1), GetBoolean(dictionary9, "compress", defaultValue: false), GetBoolean(dictionary9, "stretch", defaultValue: false));
						if (!enumerator8.MoveNext())
						{
							break;
						}
						Dictionary<string, object> dictionary10 = (Dictionary<string, object>)enumerator8.Current;
						float num65 = GetFloat(dictionary10, "time", 0f);
						float num66 = GetFloat(dictionary10, "mix", 1f);
						float num67 = GetFloat(dictionary10, "softness", 0f) * num;
						if (dictionary9.ContainsKey("curve"))
						{
							object curve5 = dictionary9["curve"];
							num64 = ReadCurve(curve5, ikConstraintTimeline, num64, num63, 0, num60, num65, num61, num66, 1f);
							num64 = ReadCurve(curve5, ikConstraintTimeline, num64, num63, 1, num60, num65, num62, num67, num);
						}
						num60 = num65;
						num61 = num66;
						num62 = num67;
						dictionary9 = dictionary10;
						num63++;
					}
					ikConstraintTimeline.Shrink(num64);
					timelines.Add(ikConstraintTimeline);
				}
			}
			if (map.ContainsKey("transform"))
			{
				foreach (KeyValuePair<string, object> item7 in (Dictionary<string, object>)map["transform"])
				{
					List<object> list4 = (List<object>)item7.Value;
					List<object>.Enumerator enumerator9 = list4.GetEnumerator();
					if (!enumerator9.MoveNext())
					{
						continue;
					}
					Dictionary<string, object> dictionary11 = (Dictionary<string, object>)enumerator9.Current;
					TransformConstraintData transformConstraintData = skeletonData.FindConstraint<TransformConstraintData>(item7.Key);
					if (transformConstraintData == null)
					{
						throw new SerializationException("Transform constraint not found: " + item7.Key);
					}
					TransformConstraintTimeline transformConstraintTimeline = new TransformConstraintTimeline(list4.Count, list4.Count * 6, skeletonData.constraints.IndexOf(transformConstraintData));
					float num68 = GetFloat(dictionary11, "time", 0f);
					float num69 = GetFloat(dictionary11, "mixRotate", 1f);
					float num70 = GetFloat(dictionary11, "mixX", 1f);
					float num71 = GetFloat(dictionary11, "mixY", num70);
					float num72 = GetFloat(dictionary11, "mixScaleX", 1f);
					float num73 = GetFloat(dictionary11, "mixScaleY", 1f);
					float num74 = GetFloat(dictionary11, "mixShearY", 1f);
					int num75 = 0;
					int num76 = 0;
					while (true)
					{
						transformConstraintTimeline.SetFrame(num75, num68, num69, num70, num71, num72, num73, num74);
						if (!enumerator9.MoveNext())
						{
							break;
						}
						Dictionary<string, object> dictionary12 = (Dictionary<string, object>)enumerator9.Current;
						float num77 = GetFloat(dictionary12, "time", 0f);
						float num78 = GetFloat(dictionary12, "mixRotate", 1f);
						float num79 = GetFloat(dictionary12, "mixX", 1f);
						float num80 = GetFloat(dictionary12, "mixY", num79);
						float num81 = GetFloat(dictionary12, "mixScaleX", 1f);
						float num82 = GetFloat(dictionary12, "mixScaleY", 1f);
						float num83 = GetFloat(dictionary12, "mixShearY", 1f);
						if (dictionary11.ContainsKey("curve"))
						{
							object curve6 = dictionary11["curve"];
							num76 = ReadCurve(curve6, transformConstraintTimeline, num76, num75, 0, num68, num77, num69, num78, 1f);
							num76 = ReadCurve(curve6, transformConstraintTimeline, num76, num75, 1, num68, num77, num70, num79, 1f);
							num76 = ReadCurve(curve6, transformConstraintTimeline, num76, num75, 2, num68, num77, num71, num80, 1f);
							num76 = ReadCurve(curve6, transformConstraintTimeline, num76, num75, 3, num68, num77, num72, num81, 1f);
							num76 = ReadCurve(curve6, transformConstraintTimeline, num76, num75, 4, num68, num77, num73, num82, 1f);
							num76 = ReadCurve(curve6, transformConstraintTimeline, num76, num75, 5, num68, num77, num74, num83, 1f);
						}
						num68 = num77;
						num69 = num78;
						num70 = num79;
						num71 = num80;
						num72 = num81;
						num73 = num82;
						num74 = num83;
						dictionary11 = dictionary12;
						num75++;
					}
					transformConstraintTimeline.Shrink(num76);
					timelines.Add(transformConstraintTimeline);
				}
			}
			if (map.ContainsKey("path"))
			{
				foreach (KeyValuePair<string, object> item8 in (Dictionary<string, object>)map["path"])
				{
					PathConstraintData pathConstraintData = skeletonData.FindConstraint<PathConstraintData>(item8.Key);
					if (pathConstraintData == null)
					{
						throw new Exception("Path constraint not found: " + item8.Key);
					}
					int constraintIndex = skeletonData.constraints.IndexOf(pathConstraintData);
					foreach (KeyValuePair<string, object> item9 in (Dictionary<string, object>)item8.Value)
					{
						List<object> list5 = (List<object>)item9.Value;
						List<object>.Enumerator keyMapEnumerator3 = list5.GetEnumerator();
						if (!keyMapEnumerator3.MoveNext())
						{
							continue;
						}
						int count3 = list5.Count;
						switch (item9.Key)
						{
						case "position":
						{
							CurveTimeline1 timeline2 = new PathConstraintPositionTimeline(count3, count3, constraintIndex);
							ReadTimeline(ref timelines, ref keyMapEnumerator3, timeline2, 0f, (pathConstraintData.positionMode == PositionMode.Fixed) ? num : 1f);
							break;
						}
						case "spacing":
						{
							CurveTimeline1 timeline = new PathConstraintSpacingTimeline(count3, count3, constraintIndex);
							ReadTimeline(ref timelines, ref keyMapEnumerator3, timeline, 0f, (pathConstraintData.spacingMode == SpacingMode.Length || pathConstraintData.spacingMode == SpacingMode.Fixed) ? num : 1f);
							break;
						}
						case "mix":
						{
							PathConstraintMixTimeline pathConstraintMixTimeline = new PathConstraintMixTimeline(count3, count3 * 3, constraintIndex);
							Dictionary<string, object> dictionary13 = (Dictionary<string, object>)keyMapEnumerator3.Current;
							float num84 = GetFloat(dictionary13, "time", 0f);
							float num85 = GetFloat(dictionary13, "mixRotate", 1f);
							float num86 = GetFloat(dictionary13, "mixX", 1f);
							float num87 = GetFloat(dictionary13, "mixY", num86);
							int num88 = 0;
							int num89 = 0;
							while (true)
							{
								pathConstraintMixTimeline.SetFrame(num88, num84, num85, num86, num87);
								if (!keyMapEnumerator3.MoveNext())
								{
									break;
								}
								Dictionary<string, object> dictionary14 = (Dictionary<string, object>)keyMapEnumerator3.Current;
								float num90 = GetFloat(dictionary14, "time", 0f);
								float num91 = GetFloat(dictionary14, "mixRotate", 1f);
								float num92 = GetFloat(dictionary14, "mixX", 1f);
								float num93 = GetFloat(dictionary14, "mixY", num92);
								if (dictionary13.ContainsKey("curve"))
								{
									object curve7 = dictionary13["curve"];
									num89 = ReadCurve(curve7, pathConstraintMixTimeline, num89, num88, 0, num84, num90, num85, num91, 1f);
									num89 = ReadCurve(curve7, pathConstraintMixTimeline, num89, num88, 1, num84, num90, num86, num92, 1f);
									num89 = ReadCurve(curve7, pathConstraintMixTimeline, num89, num88, 2, num84, num90, num87, num93, 1f);
								}
								num84 = num90;
								num85 = num91;
								num86 = num92;
								num87 = num93;
								dictionary13 = dictionary14;
								num88++;
							}
							pathConstraintMixTimeline.Shrink(num89);
							timelines.Add(pathConstraintMixTimeline);
							break;
						}
						}
					}
				}
			}
			if (map.ContainsKey("physics"))
			{
				foreach (KeyValuePair<string, object> item10 in (Dictionary<string, object>)map["physics"])
				{
					int constraintIndex2 = -1;
					if (!string.IsNullOrEmpty(item10.Key))
					{
						PhysicsConstraintData physicsConstraintData = skeletonData.FindConstraint<PhysicsConstraintData>(item10.Key);
						if (physicsConstraintData == null)
						{
							throw new Exception("Physics constraint not found: " + item10.Key);
						}
						constraintIndex2 = skeletonData.constraints.IndexOf(physicsConstraintData);
					}
					foreach (KeyValuePair<string, object> item11 in (Dictionary<string, object>)item10.Value)
					{
						List<object> list6 = (List<object>)item11.Value;
						List<object>.Enumerator keyMapEnumerator4 = list6.GetEnumerator();
						if (!keyMapEnumerator4.MoveNext())
						{
							continue;
						}
						int count4 = list6.Count;
						string key3 = item11.Key;
						float defaultValue = 0f;
						CurveTimeline1 timeline3;
						switch (key3)
						{
						case "reset":
						{
							PhysicsConstraintResetTimeline physicsConstraintResetTimeline = new PhysicsConstraintResetTimeline(count4, constraintIndex2);
							int num94 = 0;
							foreach (Dictionary<string, object> item12 in list6)
							{
								physicsConstraintResetTimeline.SetFrame(num94++, GetFloat(item12, "time", 0f));
							}
							timelines.Add(physicsConstraintResetTimeline);
							continue;
						}
						case "inertia":
							timeline3 = new PhysicsConstraintInertiaTimeline(count4, count4, constraintIndex2);
							break;
						case "strength":
							timeline3 = new PhysicsConstraintStrengthTimeline(count4, count4, constraintIndex2);
							break;
						case "damping":
							timeline3 = new PhysicsConstraintDampingTimeline(count4, count4, constraintIndex2);
							break;
						case "mass":
							timeline3 = new PhysicsConstraintMassTimeline(count4, count4, constraintIndex2);
							break;
						case "wind":
							timeline3 = new PhysicsConstraintWindTimeline(count4, count4, constraintIndex2);
							break;
						case "gravity":
							timeline3 = new PhysicsConstraintGravityTimeline(count4, count4, constraintIndex2);
							break;
						case "mix":
							defaultValue = 1f;
							timeline3 = new PhysicsConstraintMixTimeline(count4, count4, constraintIndex2);
							break;
						default:
							continue;
						}
						ReadTimeline(ref timelines, ref keyMapEnumerator4, timeline3, defaultValue, 1f);
					}
				}
			}
			if (map.ContainsKey("slider"))
			{
				foreach (KeyValuePair<string, object> item13 in (Dictionary<string, object>)map["slider"])
				{
					SliderData sliderData = skeletonData.FindConstraint<SliderData>(item13.Key);
					if (sliderData == null)
					{
						throw new Exception("Slider not found: " + item13.Key);
					}
					int constraintIndex3 = skeletonData.constraints.IndexOf(sliderData);
					foreach (KeyValuePair<string, object> item14 in (Dictionary<string, object>)item13.Value)
					{
						List<object> list7 = (List<object>)item14.Value;
						List<object>.Enumerator keyMapEnumerator5 = list7.GetEnumerator();
						if (!keyMapEnumerator5.MoveNext())
						{
							continue;
						}
						int count5 = list7.Count;
						string key4 = item14.Key;
						if (!(key4 == "time"))
						{
							if (key4 == "mix")
							{
								ReadTimeline(ref timelines, ref keyMapEnumerator5, new SliderMixTimeline(count5, count5, constraintIndex3), 1f, 1f);
							}
						}
						else
						{
							ReadTimeline(ref timelines, ref keyMapEnumerator5, new SliderTimeline(count5, count5, constraintIndex3), 1f, 1f);
						}
					}
				}
			}
			if (map.ContainsKey("attachments"))
			{
				foreach (KeyValuePair<string, object> item15 in (Dictionary<string, object>)map["attachments"])
				{
					Skin skin = skeletonData.FindSkin(item15.Key);
					foreach (KeyValuePair<string, object> item16 in (Dictionary<string, object>)item15.Value)
					{
						SlotData slotData2 = skeletonData.FindSlot(item16.Key);
						if (slotData2 == null)
						{
							throw new Exception("Attachment slot not found: " + item16.Key);
						}
						foreach (KeyValuePair<string, object> item17 in (Dictionary<string, object>)item16.Value)
						{
							Attachment attachment = skin.GetAttachment(slotData2.index, item17.Key);
							if (attachment == null)
							{
								throw new Exception("Timeline attachment not found: " + item17.Key);
							}
							foreach (KeyValuePair<string, object> item18 in (Dictionary<string, object>)item17.Value)
							{
								List<object> list8 = (List<object>)item18.Value;
								List<object>.Enumerator enumerator12 = list8.GetEnumerator();
								if (!enumerator12.MoveNext())
								{
									continue;
								}
								Dictionary<string, object> dictionary15 = (Dictionary<string, object>)enumerator12.Current;
								int count6 = list8.Count;
								string key5 = item18.Key;
								if (!(key5 == "deform"))
								{
									if (key5 == "sequence")
									{
										SequenceTimeline sequenceTimeline = new SequenceTimeline(count6, slotData2.index, attachment);
										float defaultValue2 = 0f;
										int num95 = 0;
										while (dictionary15 != null)
										{
											float num96 = GetFloat(dictionary15, "delay", defaultValue2);
											SequenceMode mode = (SequenceMode)Enum.Parse(typeof(SequenceMode), GetString(dictionary15, "mode", "hold"), ignoreCase: true);
											sequenceTimeline.SetFrame(num95, GetFloat(dictionary15, "time", 0f), mode, GetInt(dictionary15, "index", 0), num96);
											defaultValue2 = num96;
											dictionary15 = (enumerator12.MoveNext() ? ((Dictionary<string, object>)enumerator12.Current) : null);
											num95++;
										}
										timelines.Add(sequenceTimeline);
									}
									continue;
								}
								VertexAttachment vertexAttachment = (VertexAttachment)attachment;
								bool flag = vertexAttachment.bones != null;
								float[] vertices = vertexAttachment.vertices;
								int num97 = (flag ? (vertices.Length / 3 << 1) : vertices.Length);
								DeformTimeline deformTimeline = new DeformTimeline(count6, count6, slotData2.Index, vertexAttachment);
								float num98 = GetFloat(dictionary15, "time", 0f);
								int num99 = 0;
								int num100 = 0;
								while (true)
								{
									float[] array;
									if (!dictionary15.ContainsKey("vertices"))
									{
										array = (flag ? new float[num97] : vertices);
									}
									else
									{
										array = new float[num97];
										int num101 = GetInt(dictionary15, "offset", 0);
										float[] floatArray = GetFloatArray(dictionary15, "vertices", 1f);
										Array.Copy(floatArray, 0, array, num101, floatArray.Length);
										if (num != 1f)
										{
											int i = num101;
											for (int num102 = i + floatArray.Length; i < num102; i++)
											{
												array[i] *= num;
											}
										}
										if (!flag)
										{
											for (int j = 0; j < num97; j++)
											{
												array[j] += vertices[j];
											}
										}
									}
									deformTimeline.SetFrame(num99, num98, array);
									if (!enumerator12.MoveNext())
									{
										break;
									}
									Dictionary<string, object> dictionary16 = (Dictionary<string, object>)enumerator12.Current;
									float num103 = GetFloat(dictionary16, "time", 0f);
									if (dictionary15.ContainsKey("curve"))
									{
										num100 = ReadCurve(dictionary15["curve"], deformTimeline, num100, num99, 0, num98, num103, 0f, 1f, 1f);
									}
									num98 = num103;
									dictionary15 = dictionary16;
									num99++;
								}
								deformTimeline.Shrink(num100);
								timelines.Add(deformTimeline);
							}
						}
					}
				}
			}
			if (map.ContainsKey("drawOrder"))
			{
				List<object> list9 = (List<object>)map["drawOrder"];
				DrawOrderTimeline drawOrderTimeline = new DrawOrderTimeline(list9.Count);
				int count7 = skeletonData.slots.Count;
				int num104 = 0;
				foreach (Dictionary<string, object> item19 in list9)
				{
					drawOrderTimeline.SetFrame(num104, GetFloat(item19, "time", 0f), ReadDrawOrder(skeletonData, item19, count7, null));
					num104++;
				}
				timelines.Add(drawOrderTimeline);
			}
			if (map.ContainsKey("drawOrderFolder"))
			{
				foreach (Dictionary<string, object> item20 in (List<object>)map["drawOrderFolder"])
				{
					List<object> list10 = (List<object>)item20["slots"];
					int[] array2 = new int[list10.Count];
					int num105 = 0;
					foreach (string item21 in list10)
					{
						SlotData slotData3 = skeletonData.FindSlot(item21);
						if (slotData3 == null)
						{
							throw new SerializationException("Draw order folder slot not found: " + item21);
						}
						array2[num105] = slotData3.index;
						num105++;
					}
					List<object> list11 = (List<object>)item20["keys"];
					DrawOrderFolderTimeline drawOrderFolderTimeline = new DrawOrderFolderTimeline(list11.Count, array2, skeletonData.slots.Count);
					int num106 = 0;
					foreach (Dictionary<string, object> item22 in list11)
					{
						drawOrderFolderTimeline.SetFrame(num106, GetFloat(item22, "time", 0f), ReadDrawOrder(skeletonData, item22, array2.Length, array2));
						num106++;
					}
					timelines.Add(drawOrderFolderTimeline);
				}
			}
			if (map.ContainsKey("events"))
			{
				List<object> list12 = (List<object>)map["events"];
				EventTimeline eventTimeline = new EventTimeline(list12.Count);
				int num107 = 0;
				foreach (Dictionary<string, object> item23 in list12)
				{
					EventData eventData = skeletonData.FindEvent((string)item23["name"]);
					if (eventData == null)
					{
						throw new Exception("Event not found: " + item23["name"]);
					}
					Event setupPose = eventData.setupPose;
					Event obj = new Event(GetFloat(item23, "time", 0f), eventData)
					{
						intValue = GetInt(item23, "int", setupPose.intValue),
						floatValue = GetFloat(item23, "float", setupPose.floatValue),
						stringValue = GetString(item23, "string", setupPose.stringValue)
					};
					if (obj.data.AudioPath != null)
					{
						obj.volume = GetFloat(item23, "volume", setupPose.volume);
						obj.balance = GetFloat(item23, "balance", setupPose.balance);
					}
					eventTimeline.SetFrame(num107, obj);
					num107++;
				}
				timelines.Add(eventTimeline);
			}
			timelines.TrimExcess();
			float num108 = 0f;
			Timeline[] items = timelines.Items;
			int k = 0;
			for (int count8 = timelines.Count; k < count8; k++)
			{
				num108 = Math.Max(num108, items[k].Duration);
			}
			Animation animation = new Animation(name);
			animation.SetTimelines(timelines, exposedList);
			animation.Duration = num108;
			skeletonData.animations.Add(animation);
		}

		private static void ReadTimeline(ref ExposedList<Timeline> timelines, ref List<object>.Enumerator keyMapEnumerator, CurveTimeline1 timeline, float defaultValue, float scale)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)keyMapEnumerator.Current;
			float num = GetFloat(dictionary, "time", 0f);
			float num2 = GetFloat(dictionary, "value", defaultValue) * scale;
			int num3 = 0;
			int num4 = 0;
			while (true)
			{
				timeline.SetFrame(num3, num, num2);
				if (!keyMapEnumerator.MoveNext())
				{
					break;
				}
				Dictionary<string, object> dictionary2 = (Dictionary<string, object>)keyMapEnumerator.Current;
				float num5 = GetFloat(dictionary2, "time", 0f);
				float num6 = GetFloat(dictionary2, "value", defaultValue) * scale;
				if (dictionary.ContainsKey("curve"))
				{
					num4 = ReadCurve(dictionary["curve"], timeline, num4, num3, 0, num, num5, num2, num6, scale);
				}
				num = num5;
				num2 = num6;
				dictionary = dictionary2;
				num3++;
			}
			timeline.Shrink(num4);
			timelines.Add(timeline);
		}

		private static void ReadTimeline(ref ExposedList<Timeline> timelines, ref List<object>.Enumerator keyMapEnumerator, BoneTimeline2 timeline, string name1, string name2, float defaultValue, float scale)
		{
			Dictionary<string, object> dictionary = (Dictionary<string, object>)keyMapEnumerator.Current;
			float num = GetFloat(dictionary, "time", 0f);
			float value = GetFloat(dictionary, name1, defaultValue) * scale;
			float num2 = GetFloat(dictionary, name2, defaultValue) * scale;
			int num3 = 0;
			int num4 = 0;
			while (true)
			{
				timeline.SetFrame(num3, num, value, num2);
				if (!keyMapEnumerator.MoveNext())
				{
					break;
				}
				Dictionary<string, object> dictionary2 = (Dictionary<string, object>)keyMapEnumerator.Current;
				float num5 = GetFloat(dictionary2, "time", 0f);
				float num6 = GetFloat(dictionary2, name1, defaultValue) * scale;
				float num7 = GetFloat(dictionary2, name2, defaultValue) * scale;
				if (dictionary.ContainsKey("curve"))
				{
					object curve = dictionary["curve"];
					num4 = ReadCurve(curve, timeline, num4, num3, 0, num, num5, value, num6, scale);
					num4 = ReadCurve(curve, timeline, num4, num3, 1, num, num5, num2, num7, scale);
				}
				num = num5;
				value = num6;
				num2 = num7;
				dictionary = dictionary2;
				num3++;
			}
			timeline.Shrink(num4);
			timelines.Add(timeline);
		}

		private int[] ReadDrawOrder(SkeletonData skeletonData, Dictionary<string, object> keyMap, int slotCount, int[] folderSlots)
		{
			if (!keyMap.ContainsKey("offsets"))
			{
				return null;
			}
			List<object> list = (List<object>)keyMap["offsets"];
			int[] array = new int[slotCount];
			for (int num = slotCount - 1; num >= 0; num--)
			{
				array[num] = -1;
			}
			int[] array2 = new int[slotCount - list.Count];
			int num2 = 0;
			int num3 = 0;
			foreach (Dictionary<string, object> item in list)
			{
				SlotData slotData = skeletonData.FindSlot((string)item["slot"]);
				if (slotData == null)
				{
					throw new SerializationException("Draw order slot not found: " + (string)item["slot"]);
				}
				int num4;
				if (folderSlots == null)
				{
					num4 = slotData.index;
				}
				else
				{
					num4 = -1;
					for (int i = 0; i < slotCount; i++)
					{
						if (folderSlots[i] == slotData.index)
						{
							num4 = i;
							break;
						}
					}
					if (num4 == -1)
					{
						throw new SerializationException("Slot not in folder: " + (string)item["slot"]);
					}
				}
				while (num2 != num4)
				{
					array2[num3++] = num2++;
				}
				array[num2 + GetInt(item, "offset")] = num2++;
			}
			while (num2 < slotCount)
			{
				array2[num3++] = num2++;
			}
			for (int num5 = slotCount - 1; num5 >= 0; num5--)
			{
				if (array[num5] == -1)
				{
					array[num5] = array2[--num3];
				}
			}
			return array;
		}

		private static int ReadCurve(object curve, CurveTimeline timeline, int bezier, int frame, int value, float time1, float time2, float value1, float value2, float scale)
		{
			if (curve is string text)
			{
				if (text == "stepped")
				{
					timeline.SetStepped(frame);
				}
				return bezier;
			}
			List<object> list = (List<object>)curve;
			int num = value << 2;
			float cx = (float)list[num];
			float cy = (float)list[num + 1] * scale;
			float cx2 = (float)list[num + 2];
			float cy2 = (float)list[num + 3] * scale;
			SetBezier(timeline, frame, value, bezier, time1, value1, cx, cy, cx2, cy2, time2, value2);
			return bezier + 1;
		}

		private static void SetBezier(CurveTimeline timeline, int frame, int value, int bezier, float time1, float value1, float cx1, float cy1, float cx2, float cy2, float time2, float value2)
		{
			timeline.SetBezier(bezier, frame, value, time1, value1, cx1, cy1, cx2, cy2, time2, value2);
		}

		private static float[] GetFloatArray(Dictionary<string, object> map, string name, float scale)
		{
			List<object> list = (List<object>)map[name];
			float[] array = new float[list.Count];
			if (scale == 1f)
			{
				int i = 0;
				for (int count = list.Count; i < count; i++)
				{
					array[i] = (float)list[i];
				}
			}
			else
			{
				int j = 0;
				for (int count2 = list.Count; j < count2; j++)
				{
					array[j] = (float)list[j] * scale;
				}
			}
			return array;
		}

		private static int[] GetIntArray(Dictionary<string, object> map, string name)
		{
			List<object> list = (List<object>)map[name];
			int[] array = new int[list.Count];
			int i = 0;
			for (int count = list.Count; i < count; i++)
			{
				array[i] = (int)(float)list[i];
			}
			return array;
		}

		private static float GetFloat(Dictionary<string, object> map, string name, float defaultValue)
		{
			if (!map.ContainsKey(name))
			{
				return defaultValue;
			}
			return (float)map[name];
		}

		private static float GetFloat(Dictionary<string, object> map, string name)
		{
			if (!map.ContainsKey(name))
			{
				throw new ArgumentException("Named value not found: " + name);
			}
			return (float)map[name];
		}

		private static int GetInt(Dictionary<string, object> map, string name, int defaultValue)
		{
			if (!map.ContainsKey(name))
			{
				return defaultValue;
			}
			return (int)(float)map[name];
		}

		private static int GetInt(Dictionary<string, object> map, string name)
		{
			if (!map.ContainsKey(name))
			{
				throw new ArgumentException("Named value not found: " + name);
			}
			return (int)(float)map[name];
		}

		private static bool GetBoolean(Dictionary<string, object> map, string name, bool defaultValue)
		{
			if (!map.ContainsKey(name))
			{
				return defaultValue;
			}
			return (bool)map[name];
		}

		private static string GetString(Dictionary<string, object> map, string name, string defaultValue)
		{
			if (!map.ContainsKey(name))
			{
				return defaultValue;
			}
			return (string)map[name];
		}

		private static float ToColor(string hexString, int colorIndex, int expectedLength = 8)
		{
			if (hexString.Length < expectedLength)
			{
				throw new ArgumentException("Color hexadecimal length must be " + expectedLength + ", received: " + hexString, "hexString");
			}
			return (float)Convert.ToInt32(hexString.Substring(colorIndex * 2, 2), 16) / 255f;
		}

		private static Color ToColor32(string hexString, int expectedLength = 8)
		{
			if (hexString.Length < expectedLength)
			{
				throw new ArgumentException("Color hexadecimal length must be " + expectedLength + ", received: " + hexString, "hexString");
			}
			float r = (float)Convert.ToInt32(hexString.Substring(0, 2), 16) / 255f;
			float g = (float)Convert.ToInt32(hexString.Substring(2, 2), 16) / 255f;
			float b = (float)Convert.ToInt32(hexString.Substring(4, 2), 16) / 255f;
			float a = (float)Convert.ToInt32(hexString.Substring(6, 2), 16) / 255f;
			return new Color(r, g, b, a);
		}

		private static Color ToColor24(string hexString, int expectedLength = 6)
		{
			if (hexString.Length < expectedLength)
			{
				throw new ArgumentException("Color hexadecimal length must be " + expectedLength + ", received: " + hexString, "hexString");
			}
			float r = (float)Convert.ToInt32(hexString.Substring(0, 2), 16) / 255f;
			float g = (float)Convert.ToInt32(hexString.Substring(2, 2), 16) / 255f;
			float b = (float)Convert.ToInt32(hexString.Substring(4, 2), 16) / 255f;
			return new Color(r, g, b);
		}
	}
}
