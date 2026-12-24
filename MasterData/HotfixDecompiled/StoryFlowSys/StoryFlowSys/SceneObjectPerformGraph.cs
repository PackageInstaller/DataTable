namespace StoryFlowSys
{
	[ExecuteAlways]
	public class SceneObjectPerformGraph : LogicPerformGraphBase
	{
		private ObjectLogicAnimGraph _sceneObjectPerformGraph;

		private void InitSceneObjectGraph()
		{
			if (_sceneObjectPerformGraph == null)
			{
				_sceneObjectPerformGraph = new ObjectLogicAnimGraph(StartCoroutine, StopCoroutine, UpdateMode);
			}
			((ObjectLogicAnimGraph)(_sceneObjectPerformGraph)).DestroyObjectGraph();
		}

		public void TransSceneObjectAnim(Animator animator, SimplePerformConfigMeta performConfig, bool evaluateImmediately)
		{
			if (!(UnityEngine.Object)(animator) == (UnityEngine.Object)(null) && !(UnityEngine.Object)(performConfig.animationClip) == (UnityEngine.Object)(null))
			{
				((SceneObjectPerformGraph)(this)).InitSceneObjectGraph();
				((ObjectLogicAnimGraph)(_sceneObjectPerformGraph)).TransObjectAnim((Animator)(animator), (SimplePerformConfigMeta)(performConfig), ((evaluateImmediately ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		public override void Move(float deltaTime, bool evaluateImmediately)
		{
			if (_sceneObjectPerformGraph != null)
			{
				((ObjectLogicAnimGraph)(_sceneObjectPerformGraph)).UpdateObjectGraph((deltaTime));
				if (((ObjectLogicAnimGraph)(_sceneObjectPerformGraph)).LogicObjectAnimOutput != null && ((ObjectLogicAnimGraph)(_sceneObjectPerformGraph)).ObjectAnimGraphValid())
				{
					((LogicAnimBaseNode)(((ObjectLogicAnimGraph)(_sceneObjectPerformGraph)).LogicObjectAnimOutput)).Move((LogicAnimOutputNode)(((ObjectLogicAnimGraph)(_sceneObjectPerformGraph)).LogicObjectAnimOutput), (deltaTime));
				}
			}
		}

		public override void MovePostProcess(float deltaTime, bool evaluateImmediately)
		{
		}

		public override void MoveInEditorMode(float deltaTime)
		{
			if (!Application.isPlaying)
			{
				((LogicPerformGraphBase)(this)).Move((deltaTime), ((0)) != 0);
			}
		}

		public override void MovePostProcessInEditorMode(float deltaTime)
		{
			if (!Application.isPlaying)
			{
				((LogicPerformGraphBase)(this)).MovePostProcess((deltaTime), ((0)) != 0);
			}
		}

		public override void EvaluateDirty(bool force)
		{
			ObjectLogicAnimGraph sceneObjectPerformGraph = _sceneObjectPerformGraph;
			if (sceneObjectPerformGraph != null)
			{
				((ObjectLogicAnimGraph)(sceneObjectPerformGraph)).EvaluateDirty(((force ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		protected override void MarkOutputsDirty()
		{
			ObjectLogicAnimGraph sceneObjectPerformGraph = _sceneObjectPerformGraph;
			if (sceneObjectPerformGraph != null)
			{
				((ObjectLogicAnimGraph)(sceneObjectPerformGraph)).MarkOutputDirty();
			}
		}

		protected override void Destroy()
		{
			if (_sceneObjectPerformGraph != null)
			{
				((ObjectLogicAnimGraph)(_sceneObjectPerformGraph)).DestroyObjectGraph();
			}
		}
	}
}
