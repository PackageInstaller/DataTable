namespace StoryFlowSequencer
{
	internal static class StoryFlowProjectBackendAdapter
	{
		internal static IStoryFlowFaceDetailBackend CreateFaceDetailBackend(GameObject actor)
		{
			return new StoryFlowFacialExpressionFaceDetailBackend(actor);
		}

		internal static IStoryFlowIKBackend CreateIKBackend(GameObject actor)
		{
			return new StoryFlowRigConstraintIKBackend(actor);
		}

		internal static StoryFlowHandCorrectionParams? ResolveHandCorrectionDefault(GameObject actor)
		{
			int num = 1;
			CCollTable cCollTable = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					cCollTable = ((TbColl)(((Tables)(CfgManager.tables)).TbColl)).GetOrDefault((num2));
					num = ((cCollTable == null) ? 0 : 4);
					break;
				case 0:
					return null;
				case 3:
					return null;
				default:
					num2 = StoryFlowCharacterManager.GetRegisteredCharacterId((GameObject)(actor));
					num = ((num2 != 0) ? 2 : 3);
					break;
				case 4:
					return new StoryFlowHandCorrectionParams((StoryFlowHandIKControlType)(0), new Vector3(((Vector)(((CCollTable)(cCollTable)).BreastOffset)).X, ((Vector)(((CCollTable)(cCollTable)).BreastOffset)).Y, ((Vector)(((CCollTable)(cCollTable)).BreastOffset)).Z), ((CCollTable)(cCollTable)).BreastRadius, new Vector3(((Vector)(((CCollTable)(cCollTable)).WaistOffset)).X, ((Vector)(((CCollTable)(cCollTable)).WaistOffset)).Y, ((Vector)(((CCollTable)(cCollTable)).WaistOffset)).Z), ((CCollTable)(cCollTable)).WaistRadius, new Vector3(((Vector)(((CCollTable)(cCollTable)).SkirtOffset)).X, ((Vector)(((CCollTable)(cCollTable)).SkirtOffset)).Y, ((Vector)(((CCollTable)(cCollTable)).SkirtOffset)).Z), ((CCollTable)(cCollTable)).SkirtRadius, Vector3.zero, 1913848805, Vector3.zero, 1913848805);
				}
			}
		}

		internal static void BindHandheldInstance(GameObject actor, GameObject instance)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(actor) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					CharMaterialController.BindLightFollowSource((GameObject)(instance), (Transform)(((GameObject)(actor)).transform));
					return;
				}
				num = 1;
			}
		}
	}
}
