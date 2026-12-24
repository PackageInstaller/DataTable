namespace StoryFlowSys
{
	public static class CharacterFaceAssetRoute
	{
		public readonly struct EyeAndBrowAssetRef(int id, string fileName, string detail, bool isReady, bool isLoop)
		{
			public readonly int ID = id;

			public readonly string FileName = fileName;

			public readonly string Detail = detail;

			public readonly bool IsReady = isReady;

			public readonly bool IsLoop = isLoop;
		}

		public readonly struct MouthAssetRef
		{
			public readonly int ID;

			public readonly string FileName;

			public readonly string Detail;

			public readonly bool IsReady;

			public readonly bool IsLoop;

			public readonly string CloseBS;

			public readonly float MaxCloseWeight;

			public readonly string A;

			public readonly float AMaxWeight;

			public readonly string I;

			public readonly float IMaxWeight;

			public readonly string U;

			public readonly float UMaxWeight;

			public readonly string E;

			public readonly float EMaxWeight;

			public readonly string O;

			public readonly float OMaxWeight;

			public MouthAssetRef(CEditorMouthAssets c)
			{
				this = default;
				ID = ((CEditorMouthAssets)(c)).ID;
				FileName = ((CEditorMouthAssets)(c)).FileName;
				Detail = ((CEditorMouthAssets)(c)).Detail;
				IsReady = ((CEditorMouthAssets)(c)).IsReady;
				IsLoop = ((CEditorMouthAssets)(c)).IsLoop;
				CloseBS = ((CEditorMouthAssets)(c)).CloseBS;
				MaxCloseWeight = ((CEditorMouthAssets)(c)).MaxCloseWeight;
				A = ((CEditorMouthAssets)(c)).A;
				AMaxWeight = ((CEditorMouthAssets)(c)).AMaxWeight;
				I = ((CEditorMouthAssets)(c)).I;
				IMaxWeight = ((CEditorMouthAssets)(c)).IMaxWeight;
				U = ((CEditorMouthAssets)(c)).U;
				UMaxWeight = ((CEditorMouthAssets)(c)).UMaxWeight;
				E = ((CEditorMouthAssets)(c)).E;
				EMaxWeight = ((CEditorMouthAssets)(c)).EMaxWeight;
				O = ((CEditorMouthAssets)(c)).O;
				OMaxWeight = ((CEditorMouthAssets)(c)).OMaxWeight;
			}

			public MouthAssetRef(CEditorNewMouthAssets c)
			{
				this = default;
				ID = ((CEditorNewMouthAssets)(c)).ID;
				FileName = ((CEditorNewMouthAssets)(c)).FileName;
				Detail = ((CEditorNewMouthAssets)(c)).Detail;
				IsReady = ((CEditorNewMouthAssets)(c)).IsReady;
				IsLoop = ((CEditorNewMouthAssets)(c)).IsLoop;
				CloseBS = ((CEditorNewMouthAssets)(c)).CloseBS;
				MaxCloseWeight = ((CEditorNewMouthAssets)(c)).MaxCloseWeight;
				A = ((CEditorNewMouthAssets)(c)).A;
				AMaxWeight = ((CEditorNewMouthAssets)(c)).AMaxWeight;
				I = ((CEditorNewMouthAssets)(c)).I;
				IMaxWeight = ((CEditorNewMouthAssets)(c)).IMaxWeight;
				U = ((CEditorNewMouthAssets)(c)).U;
				UMaxWeight = ((CEditorNewMouthAssets)(c)).UMaxWeight;
				E = ((CEditorNewMouthAssets)(c)).E;
				EMaxWeight = ((CEditorNewMouthAssets)(c)).EMaxWeight;
				O = ((CEditorNewMouthAssets)(c)).O;
				OMaxWeight = ((CEditorNewMouthAssets)(c)).OMaxWeight;
			}
		}

		public const string AnimTransPlayableConfigPath = "Common_AnimTransPlayableConfig";

		public unsafe static FaceBindingVersion GetFaceAssetVersion(GameObject actor)
		{
			CharacterPerformGraph characterPerformGraph = default;
						goto __obf_state_272_default;
			__obf_state_272_2:
				if (((GameObject)(actor)).TryGetComponent(out *(CharacterPerformGraph*)((UIntPtr)(&characterPerformGraph))))
				{
					goto __obf_state_272_1;
				}
				goto IL_0087;
			__obf_state_272_default:
				if (!(UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
				{
					goto __obf_state_272_2;
				}
				goto IL_0087;
			__obf_state_272_1:
				if (((CharacterPerformGraph)(characterPerformGraph)).FaceBinding == null)
				{
					goto IL_0087;
				}
				goto __obf_state_272_0;
			__obf_state_272_4:
				return (FaceBindingVersion)ExprUtility.Multiply((-1691519837), (0));
			__obf_state_272_0:
				{
					return ((CharacterFaceBinding)(((CharacterPerformGraph)(characterPerformGraph)).FaceBinding)).Version;
				}
			IL_0087:
				goto __obf_state_272_4;


		}

		public unsafe static bool TryGetEyeAndBrowAsset(GameObject actor, int animClipKey, out EyeAndBrowAssetRef result)
		{
			return CharacterFaceAssetRoute.TryGetEyeAndBrowAssetByVersion((FaceBindingVersion)((int)CharacterFaceAssetRoute.GetFaceAssetVersion((GameObject)(actor))), (animClipKey), out result);
		}

		public unsafe static bool TryGetMouthAsset(GameObject actor, int animClipKey, out MouthAssetRef result)
		{
			return CharacterFaceAssetRoute.TryGetMouthAssetByVersion((FaceBindingVersion)((int)CharacterFaceAssetRoute.GetFaceAssetVersion((GameObject)(actor))), (animClipKey), out result);
		}

		public static bool TryGetEyeAndBrowAssetByVersion(FaceBindingVersion version, int animClipKey, out EyeAndBrowAssetRef result)
		{
			int num = 7;
			CEditorNewEyeAndBrowAssets cEditorNewEyeAndBrowAssets = default;
			CEditorEyeAndBrowAssets cEditorEyeAndBrowAssets = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((version != (FaceBindingVersion)2) ? 3 : 4);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
					result = new EyeAndBrowAssetRef(((CEditorNewEyeAndBrowAssets)(cEditorNewEyeAndBrowAssets)).ID, ((CEditorNewEyeAndBrowAssets)(cEditorNewEyeAndBrowAssets)).FileName, ((CEditorNewEyeAndBrowAssets)(cEditorNewEyeAndBrowAssets)).Detail, ((CEditorNewEyeAndBrowAssets)(cEditorNewEyeAndBrowAssets)).IsReady, ((CEditorNewEyeAndBrowAssets)(cEditorNewEyeAndBrowAssets)).IsLoop);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					result = new EyeAndBrowAssetRef(((CEditorEyeAndBrowAssets)(cEditorEyeAndBrowAssets)).ID, ((CEditorEyeAndBrowAssets)(cEditorEyeAndBrowAssets)).FileName, ((CEditorEyeAndBrowAssets)(cEditorEyeAndBrowAssets)).Detail, ((CEditorEyeAndBrowAssets)(cEditorEyeAndBrowAssets)).IsReady, ((CEditorEyeAndBrowAssets)(cEditorEyeAndBrowAssets)).IsLoop);
					return (byte)(1) != 0;
				case 4:
					cEditorNewEyeAndBrowAssets = ((TbCEditorNewEyeAndBrowAssets)(((Tables)(CfgManager.tables)).TbCEditorNewEyeAndBrowAssets)).GetOrDefault((animClipKey));
					num = ((cEditorNewEyeAndBrowAssets == null) ? 8 : 0);
					break;
				case 8:
					return (byte)(0) != 0;
				case 5:
					cEditorEyeAndBrowAssets = ((TbCEditorEyeAndBrowAssets)(((Tables)(CfgManager.tables)).TbCEditorEyeAndBrowAssets)).GetOrDefault((animClipKey));
					num = ((cEditorEyeAndBrowAssets != null) ? 6 : 1);
					break;
				default:
					result = default;
					num = ((version != (FaceBindingVersion)(1)) ? 2 : 5);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public static bool TryGetMouthAssetByVersion(FaceBindingVersion version, int animClipKey, out MouthAssetRef result)
		{
			int num = 7;
			CEditorNewMouthAssets cEditorNewMouthAssets = default;
			CEditorMouthAssets cEditorMouthAssets = default;
			while (true)
			{
				switch (num)
				{
				default:
					result = default;
					num = ((version == (FaceBindingVersion)ExprUtility.Xor((-2097817526), (-2097817525))) ? 6 : 4);
					break;
				case 1:
					cEditorNewMouthAssets = ((TbCEditorNewMouthAssets)(((Tables)(CfgManager.tables)).TbCEditorNewMouthAssets)).GetOrDefault((animClipKey));
					num = ((cEditorNewMouthAssets == null) ? 5 : 8);
					break;
				case 8:
					result = new MouthAssetRef(cEditorNewMouthAssets);
					return (byte)(1) != 0;
				case 4:
					num = ((version != (FaceBindingVersion)2) ? 0 : 1);
					break;
				case 3:
					return (byte)(0) != 0;
				case 2:
					result = new MouthAssetRef(cEditorMouthAssets);
					return (byte)(1) != 0;
				case 6:
					cEditorMouthAssets = ((TbCEditorMouthAssets)(((Tables)(CfgManager.tables)).TbCEditorMouthAssets)).GetOrDefault((animClipKey));
					num = ((cEditorMouthAssets == null) ? 3 : 2);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}
	}
}
