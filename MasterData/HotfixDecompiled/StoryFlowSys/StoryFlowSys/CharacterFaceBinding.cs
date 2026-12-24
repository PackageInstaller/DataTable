namespace StoryFlowSys
{
	public sealed class CharacterFaceBinding : IEquatable<CharacterFaceBinding>
	{
		public const string FailNoConfig = "动画配置缺失";

		public const string FailNoComposition = "动画配置未挂 BS 组合配置";

		public const string FailUnknownVersion = "无法判定新旧版本（标志 BS 证据不足）";

		public const string FailNoProfile = "对应版本的面部配置未挂";

		public AnimTransPlayableConfig Config { get; }

		public BlendShapeCompositionConfig Composition { get; }

		public AnimTransFaceProfile Profile { get; }

		public FaceBindingVersion Version { get; }

		private CharacterFaceBinding(AnimTransPlayableConfig config, BlendShapeCompositionConfig composition, AnimTransFaceProfile profile, FaceBindingVersion version)
		{
			Config = config;
			Composition = composition;
			Profile = profile;
			Version = version;
		}

		public static bool TryResolve(GameObject actor, AnimTransPlayableConfig config, out CharacterFaceBinding binding, out string failReason)
		{
			int num = 2;
			BlendShapeCompositionConfig blendShapeCompositionConfig = default;
			AnimTransFaceProfile animTransFaceProfile = default;
			FaceBindingVersion faceBindingVersion = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					failReason = "对应版本的面部配置未挂";
					return (byte)(0) != 0;
				case 7:
					blendShapeCompositionConfig = config.blendShapeCompositionConfig;
					num = ((UnityEngine.Object)(blendShapeCompositionConfig) == (UnityEngine.Object)(null) ? 0 : 4);
					break;
				case 0:
					failReason = "动画配置未挂 BS 组合配置";
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					binding = null;
					failReason = null;
					num = ((!(UnityEngine.Object)(config) == (UnityEngine.Object)(null)) ? 7 : 5);
					break;
				case 3:
					failReason = "无法判定新旧版本（标志 BS 证据不足）";
					return (byte)(0) != 0;
				case 1:
					animTransFaceProfile = ((AnimTransPlayableConfig)(config)).GetFaceProfile((FaceBindingVersion)((int)faceBindingVersion));
					num = ((!(UnityEngine.Object)(animTransFaceProfile) == (UnityEngine.Object)(null)) ? 6 : 8);
					break;
				case 4:
					faceBindingVersion = BlendShapeCompositionResolver.DetectBindingVersion((GameObject)(actor), (BlendShapeCompositionConfig)(blendShapeCompositionConfig));
					num = ((faceBindingVersion != FaceBindingVersion.Unknown) ? 1 : 3);
					break;
				case 5:
					failReason = "动画配置缺失";
					return (byte)(0) != 0;
				case 6:
					binding = new CharacterFaceBinding(config, blendShapeCompositionConfig, animTransFaceProfile, faceBindingVersion);
					return (byte)(1) != 0;
				}
			}
		}

		public bool Equals(CharacterFaceBinding other)
		{
			int num;
			if (other != null)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_007f;
			IL_007f:
			num = 3;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 1:
					return (UnityEngine.Object)(((CharacterFaceBinding)(this)).Profile) == (UnityEngine.Object)(((CharacterFaceBinding)(other)).Profile);
				case 2:
					if ((UnityEngine.Object)(((CharacterFaceBinding)(this)).Composition) == (UnityEngine.Object)(((CharacterFaceBinding)(other)).Composition))
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					if ((UnityEngine.Object)(((CharacterFaceBinding)(this)).Config) == (UnityEngine.Object)(((CharacterFaceBinding)(other)).Config))
					{
						num = 2;
						continue;
					}
					break;
				default:
					if (((CharacterFaceBinding)(this)).Version == ((CharacterFaceBinding)(other)).Version)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					return (byte)(0) != 0;
				}
				break;
			}
			goto IL_007f;
		}

		public override bool Equals(object obj)
		{
			return ((CharacterFaceBinding)(this)).Equals((CharacterFaceBinding)(obj as CharacterFaceBinding));
		}

		public override int GetHashCode()
		{
			int num = 1;
			int num11 = default;
			int num14 = default;
			int num17 = default;
			int num16 = default;
			int num5 = default;
			int num8 = default;
			int num9 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				int num10;
				int num12;
				int num13;
				int num15;
				int num4;
				int num6;
				switch (num)
				{
				case 4:
					num10 = num11;
					num12 = 0;
					goto IL_016c;
				case 2:
					num13 = num14;
					num15 = 0;
					goto IL_01bc;
				case 7:
				{
					int num19 = (num17 + num16) * (31);
					if (!(UnityEngine.Object)(((CharacterFaceBinding)(this)).Profile) != (UnityEngine.Object)(null))
					{
						num14 = num19;
						num = 2;
					}
					else
					{
						num14 = num19;
						num = 8;
					}
					break;
				}
				default:
				{
					int num18 = (int)((CharacterFaceBinding)(this)).Version * (31);
					if (!(UnityEngine.Object)(((CharacterFaceBinding)(this)).Config) != (UnityEngine.Object)(null))
					{
						num11 = num18;
						num = 4;
					}
					else
					{
						num11 = num18;
						num = 0;
					}
					break;
				}
				case 3:
					num4 = num5;
					num6 = 0;
					goto IL_0193;
				case 0:
					num10 = num11;
					num12 = ((CharacterFaceBinding)(this)).Config.GetHashCode();
					goto IL_016c;
				case 8:
					num13 = num14;
					num15 = ((CharacterFaceBinding)(this)).Profile.GetHashCode();
					goto IL_01bc;
				case 9:
				{
					int num7 = ExprUtility.Multiply((num8 + num9), (ExprUtility.Add((-883016648), (883016679))));
					if (!(UnityEngine.Object)(((CharacterFaceBinding)(this)).Composition) != (UnityEngine.Object)(null))
					{
						num5 = num7;
						num = 3;
					}
					else
					{
						num5 = num7;
						num = 6;
					}
					break;
				}
				case 6:
					num4 = num5;
					num6 = ((CharacterFaceBinding)(this)).Composition.GetHashCode();
					goto IL_0193;
				case 5:
					{
						return num2 + num3;
					}
					IL_016c:
					num9 = num12;
					num8 = num10;
					num = 9;
					break;
					IL_0193:
					num16 = num6;
					num17 = num4;
					num = 7;
					break;
					IL_01bc:
					num3 = num15;
					num2 = num13;
					num = 5;
					break;
				}
			}
		}

		public static bool AreSame(CharacterFaceBinding a, CharacterFaceBinding b)
		{
			return ((a != null && b != null) ? 0 : ((a == null) ? 1 : 2)) switch
			{
				2 => (byte)(0) != 0, 
				0 => ((CharacterFaceBinding)(a)).Equals((CharacterFaceBinding)(b)), 
				_ => b == null, 
			};
		}
	}
}
