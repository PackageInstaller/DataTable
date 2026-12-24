namespace Game.Base.UniScript.FlowCanvas
{
	public abstract class CutsceneNodeBaseHandler<T> : AExecTriggerNodeHandler<T>, ICutsceneDependencyProvider where T : CutsceneNodeBase
	{
		public override void OnNodePreload(T flowNode, List<string> lstRes)
		{
			if (!string.IsNullOrEmpty(flowNode.res))
			{
				lstRes.Add(flowNode.res);
			}
		}

		public virtual CutsceneResourceManifest GetCutsceneDependencies(T flowNode, List<string> lstRes, List<Func<ETTask>> lstExtra)
		{
			if (flowNode == null)
			{
				return null;
			}
			if (string.IsNullOrEmpty(flowNode.res))
			{
				return null;
			}
			((CutsceneNodeBase)(flowNode)).cutscenePrefab = (GameObject)(AssetCache.GetCacheObject((string)(flowNode.res)).obj as GameObject);
			if ((UnityEngine.Object)(((CutsceneNodeBase)(flowNode)).cutscenePrefab) == (UnityEngine.Object)(null))
			{
				return null;
			}
			Cutscene cutscene = ((GameObject)(((CutsceneNodeBase)(flowNode)).cutscenePrefab)).GetComponent<Cutscene>();
			if ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
			{
				return null;
			}
			return CollectCutsceneManifest(flowNode, cutscene, lstRes, lstExtra);
		}

		protected static CutsceneResourceManifest CollectCutsceneManifest(CutsceneNodeBase nodeBase, Cutscene cutscene, List<string> lstRes, List<Func<ETTask>> lstExtra)
		{
			if (nodeBase == null || (UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
			{
				return null;
			}
			Story story = ((Node)(nodeBase)).GraphAgent<Story>();
			cutscene.OwnerStoryId = ((story != null) ? ((Story)(story)).StoryId : (0));
			return nodeBase.cutsceneResourceManifest = ((Cutscene)(cutscene)).GetResourceManifest((List<string>)(lstRes), (List<Func<ETTask>>)(lstExtra));
		}

		CutsceneResourceManifest ICutsceneDependencyProvider.GetCutsceneDependencies(CutsceneNodeBase nodeBase, List<string> lstRes, List<Func<ETTask>> lstExtra)
		{
			if (nodeBase == null)
			{
				return null;
			}
			nodeBase.manifestCollectionStatus = "Collecting";
			nodeBase.cutsceneResourceManifest = null;
			try
			{
				CutsceneResourceManifest result = (nodeBase.cutsceneResourceManifest = GetCutsceneDependencies(nodeBase as T, lstRes, lstExtra) ?? new CutsceneResourceManifest());
				nodeBase.manifestCollectionStatus = "Completed";
				return result;
			}
			catch (Exception ex)
			{
				string[] array = new string[5];
				array[ExprUtility.Multiply((-1691519837), (0))] = "Failed (";
				array[1] = ex.GetType().Name;
				array[2] = ": ";
				array[3] = ex.Message;
				array[ExprUtility.Add((2018297415), (-2018297411))] = ")";
				nodeBase.manifestCollectionStatus = string.Concat(array);
				throw;
			}
		}
	}
}
