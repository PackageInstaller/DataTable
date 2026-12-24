namespace VGame.Mono.Graphics
{
	[Serializable]
	[CreateAssetMenu(fileName = "CharacterLightData", menuName = "CustomData/角色灯光配置数据", order = 1)]
	public class CharacterLightData : ScriptableObject
	{
		[CompilerGenerated]
		private sealed class <GetColorCardPresetNames>d__102 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private string <>2__current;

			private int <>l__initialThreadId;

			public CharacterLightData <>4__this;

			private List<CharacterColorCardPreset>.Enumerator <>7__wrap1;

			string IEnumerator<string>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <GetColorCardPresetNames>d__102(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = 1;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (num2 == (1))
						{
							goto IL_0048;
						}
						return;
					default:
						{
							num2 = <>1__state;
							if (num2 != -3)
							{
								break;
							}
							goto IL_0048;
						}
						IL_0048:
						try
						{
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((CharacterLightData.<GetColorCardPresetNames>d__102)(this)).<>m__Finally1();
								break;
							}
						}
					}
					num = 0;
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = 5;
					CharacterLightData characterLightData = default;
					int num2 = default;
					CharacterColorCardPreset current = default;
					while (true)
					{
						switch (num)
						{
						case 3:
							<>7__wrap1 = characterLightData.ColorCard.presets.GetEnumerator();
							<>1__state = -3;
							goto IL_0081;
						case 8:
							num = ((num2 == ExprUtility.Xor((-2097817526), (-2097817525))) ? 7 : 6);
							break;
						case 1:
							if (characterLightData.ColorCard.presets == null)
							{
								goto IL_011e;
							}
							num = 3;
							break;
						case 4:
							<>1__state = -1;
							if (!(UnityEngine.Object)(characterLightData.ColorCard) == (UnityEngine.Object)(null))
							{
								num = 1;
								break;
							}
							goto IL_011e;
						case 10:
							<>2__current = current.name;
							<>1__state = 1;
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						default:
							num2 = <>1__state;
							characterLightData = <>4__this;
							num = ((num2 != 0) ? 8 : 4);
							break;
						case 11:
							current = <>7__wrap1.Current;
							if (current != null)
							{
								num = 10;
								break;
							}
							goto IL_0081;
						case 6:
							return (byte)(0) != 0;
						case 2:
							num = ((!<>7__wrap1.MoveNext()) ? 0 : 11);
							break;
						case 9:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 7:
							<>1__state = -3;
							goto IL_0081;
						case 0:
							{
								((CharacterLightData.<GetColorCardPresetNames>d__102)(this)).<>m__Finally1();
								<>7__wrap1 = default;
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							}
							IL_011e:
							num = 9;
							break;
							IL_0081:
							num = 2;
							break;
						}
					}
				}
				catch
				{
					//try-fault
					switch (0)
					{
					default:
						((IDisposable)(this)).Dispose();
						break;
					}
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<string> IEnumerable<string>.GetEnumerator()
			{
				int num = 2;
				<GetColorCardPresetNames>d__102 result;
				while (true)
				{
					switch (num)
					{
					case 0:
						<>1__state = 0;
						result = this;
						break;
					case 3:
						if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
						{
							num = 0;
							continue;
						}
						goto IL_001e;
					case 1:
						result = new <GetColorCardPresetNames>d__102(ExprUtility.Multiply((-1691519837), (0)))
						{
							<>4__this = <>4__this
						};
						break;
					default:
						{
							if (<>1__state == -2)
							{
								num = 3;
								continue;
							}
							goto IL_001e;
						}
						IL_001e:
						num = 1;
						continue;
					}
					break;
				}
				return result;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<string>)(this)).GetEnumerator();
			}
		}

		public CharacterLightBool DisableGlobalLight;

		public CharacterLightBool UseMaterialLight;

		public CharacterLightBool UseMaterialLightShadow;

		public CharacterLightVector3 MainLightDir;

		public CharacterLightBool UseMainShadowDirSplit;

		public CharacterLightVector3 MainLightShadowDir;

		public CharacterLightBool UseWeaponMainLightDirSplit;

		public CharacterLightVector3 WeaponMainLightDir;

		public CharacterLightBool UseHairMainLightDirSplit;

		public CharacterLightVector3 HairMainLightDir;

		public CharacterLightBool IsLightFollowCharacter;

		public CharacterLightBool IsLightFollowCamera;

		public CharacterLightBool MaintainCharacterLightDarkSeparation;

		public CharacterLightHDRColor MainlightColor;

		public CharacterLightHDRColor LocalShadowColor;

		public CharacterLightHDRColor LocalLightColor;

		public CharacterLightBool DisableSceneShadow;

		public CharacterLightBool EnableSceneShadow_Face;

		public CharacterLightBool HairPaintedShadowFollowMainLight;

		public CharacterLightFloat AlbedoSmoothness;

		[Tooltip("只应用勾选的阴影色，未勾选项沿用角色或下层模板的值。")]
		public CharMaterialController.MatIdShadowColors BodyShadowColors = CharMaterialController.MatIdShadowColors.CreateDefault();

		[Tooltip("只应用勾选的阴影色，未勾选项沿用角色或下层模板的值。")]
		public CharMaterialController.MatIdShadowColors HairShadowColors = CharMaterialController.MatIdShadowColors.CreateDefault();

		public CharacterLightFloat OutlineWidth;

		public CharacterLightBool ScaleOutlineWidthWithParent;

		[Tooltip("按角色内的相对路径定位 Mesh（如 Mesh_Lod0/Mesh_Body01），各 LOD 独立配置。勾选的槽位优先于角色控制器上的 Mesh 描边覆盖，未勾选的槽位沿用控制器配置或材质默认值。勾选本项但列表为空表示清空模板描边层。模板过渡时整体切换，不插值。")]
		public CharacterLightOutlineColorOverrideList OutlineColorOverrides;

		public CharacterLightBool Use360SDF;

		public CharacterLightFloat DiffuseBiasBias;

		public CharacterLightBool UseFixSDF;

		public CharacterLightFloat FixSDFBias;

		public CharacterLightEnum<CharMaterialController.FaceShadowLockMode> LockFaceShadowSide;

		public CharacterLightBool FixFace;

		public CharacterLightHDRColor FaceLocalLightColor = new CharacterLightHDRColor
		{
			value = Color.white
		};

		public CharacterLightHDRColor FaceLocalShadowColor = new CharacterLightHDRColor
		{
			value = Color.white
		};

		public CharacterLightBool UseFaceAlbedoSmoothnessSplit;

		public CharacterLightFloat FaceAlbedoSmoothness = new CharacterLightFloat
		{
			value = 1657413863
		};

		public CharacterLightBool UseFaceSDFAngleLimit;

		public CharacterLightFloat FaceSDFFrontLimitAngle = new CharacterLightFloat
		{
			value = 942803408
		};

		public CharacterLightFloat FaceSDFBackLimitAngle = new CharacterLightFloat
		{
			value = 22333463
		};

		public CharacterLightBool IsControlEyeColor;

		public CharacterLightHDRColor EyeColor;

		public CharacterLightFloat EyeLightAmount;

		public CharacterLightFloat EyeShadowLightAmount;

		public CharacterLightHDRColor EyeShadowColor;

		public CharacterLightBool IsControlFringeShadowColor;

		public CharacterLightHDRColor FringeShadowColor;

		public CharacterLightBool IsControlFringeShadowOffset;

		public CharacterLightFloat ScreenOffsetScaleX;

		public CharacterLightFloat ScreenOffsetScaleY;

		public CharacterLightEnum<CharMaterialController.RimLightingMode> RimLightingMode;

		[Tooltip("开启后，在 Story 边缘光模式下自动乘角色 Prefab 的 Body / Hair 边缘光叠加色。")]
		public CharacterLightBool UseRimTintColor;

		public CharacterLightBool UseRimTextureMask = new CharacterLightBool
		{
			value = ((byte)(1) != 0)
		};

		public CharacterLightEnum<CharMaterialController.RimLightIndependentParameter> HairRimLightParameters;

		public CharacterLightHDRColor RimlightColor;

		public CharacterLightFloat MixAmount;

		public CharacterLightFloat RimShadowIntensity;

		public CharacterLightFloat RimColorMixAmount;

		public CharacterLightBool UseRimDir;

		public CharacterLightVector3 RimLightDir;

		public CharacterLightFloat WorldSpaceRimPower;

		public CharacterLightFloat WorldSpaceRimOffset;

		public CharacterLightHDRColor ScreenSpaceRimColor;

		public CharacterLightFloat ScreenSpaceRimIntensity;

		public CharacterLightBool ScreenSpaceUseRimDir;

		public CharacterLightVector3 ScreenSpaceRimLightDir;

		public CharacterLightFloat RimWidth;

		public CharacterLightFloat RimThreshold;

		public CharacterLightFloat HairRimWidth;

		public CharacterLightFloat HairRimThreshold;

		public CharacterLightBool ScreenSpaceRimBacklightOnly;

		public CharacterLightFloat ScreenSpaceRimBacklightSoftness = new CharacterLightFloat
		{
			value = 1657413863
		};

		public CharacterLightHDRColor BattleRimLitColor;

		public CharacterLightRange01 BattleRimLitRange;

		public CharacterLightHDRColor BattleRimShadowColor;

		public CharacterLightRange01 BattleRimShadowRange;

		public CharacterLightRange01 BattleRimSplitRange;

		public CharacterLightEnum<CharMaterialController.BattleRimLightIndependentParameter> HairBattleRimLightParameters;

		public CharacterLightHDRColor HairBattleRimLitColor;

		public CharacterLightRange01 HairBattleRimLitRange;

		public CharacterLightHDRColor HairBattleRimShadowColor;

		public CharacterLightRange01 HairBattleRimShadowRange;

		public CharacterLightRange01 HairBattleRimSplitRange;

		public CharacterLightHDRColor HairRimlightColor;

		public CharacterLightFloat HairMixAmount;

		public CharacterLightFloat HairRimShadowIntensity;

		public CharacterLightFloat HairRimColorMixAmount;

		public CharacterLightBool HairUseRimDir;

		public CharacterLightVector3 HairRimLightDir;

		public CharacterLightFloat HairWorldSpaceRimPower;

		public CharacterLightFloat HairWorldSpaceRimOffset;

		[Tooltip("角色的 prefab 名命中某一项时，用该项勾选的方向替换本模板的边缘光方向；未命中或未勾选的方向沿用本模板配置。多项同时命中时取靠前的一项")]
		public List<CharacterRimLightDirEntry> CharacterRimLightDirs = new List<CharacterRimLightDirEntry>();

		public CharacterLightBool FullDisableSelfShadow;

		public CharacterLightFloat SelfShadow;

		public CharacterLightVector3 CapsuleAOShadowDir;

		public CharacterLightFloat CAOShadowIntensity;

		public CharacterLightFloat CAOShadowSharpness;

		public CharacterLightVFXData VFX;

		public CharacterColorCard ColorCard;

		public string ColorCardPreset;

		private bool IsColorCardPresetMissing => ((CharacterLightData)(this)).GetColorCardPreset() == null;

		public CharacterRimLightDirEntry FindCharacterRimLightDir(string characterPrefabName)
		{
			CharacterRimLightDirEntry characterRimLightDirEntry = default;
			int num2 = default;
						goto __obf_state_237_default;
			__obf_state_237_1:
				if (string.IsNullOrEmpty(characterPrefabName))
				{
					goto IL_00dc;
				}
				goto __obf_state_237_4;
			__obf_state_237_default:
				if (CharacterRimLightDirs != null)
				{
					goto __obf_state_237_1;
				}
				goto IL_00dc;
			__obf_state_237_7:
				if (characterRimLightDirEntry.Characters.Contains(characterPrefabName))
				{
					return characterRimLightDirEntry;
				}
				goto IL_0068;
			__obf_state_237_5:
				if (characterRimLightDirEntry.Characters != null)
				{
					goto __obf_state_237_7;
				}
				goto IL_0068;
			__obf_state_237_6:
				characterRimLightDirEntry = CharacterRimLightDirs[num2];
				if (characterRimLightDirEntry != null)
				{
					goto __obf_state_237_5;
				}
				goto IL_0068;
			__obf_state_237_0:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0070;
			__obf_state_237_3:
				if (num2 < CharacterRimLightDirs.Count)
				{
					goto __obf_state_237_6;
				}
				return null;
			__obf_state_237_4:
				{
					num2 = 0;
					goto IL_0070;
				}
			IL_0068:
				goto __obf_state_237_0;
			IL_0070:
				goto __obf_state_237_3;
			IL_00dc:
				return null;


		}

		public CharacterColorCardPreset GetColorCardPreset()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(ColorCard) != (UnityEngine.Object)(null))
					{
						return null;
					}
					break;
				case 1:
					return ((CharacterColorCard)(ColorCard)).Find((string)(ColorCardPreset));
				}
				num = 1;
			}
		}

		[IteratorStateMachine(typeof(<GetColorCardPresetNames>d__102))]
		private IEnumerable<string> GetColorCardPresetNames()
		{
			return new <GetColorCardPresetNames>d__102(-2)
			{
				<>4__this = this
			};
		}
	}
}
