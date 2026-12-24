namespace StoryFlowSys
{
	public class ObjectLogicAnimGraph
	{
		private DirectorUpdateMode _updateMode;

		private SimpleAnimTransSubGraph _objectSubGraph;

		private bool _objectGraphCreated;

		public Animator ObjectAnimator { get; set; }

		public LogicAnimOutputNode LogicObjectAnimOutput { get; set; }

		public Func<IEnumerator, Coroutine> CustomStartCoroutine { get; set; }

		public Action<Coroutine> CustomStopCoroutine { get; set; }

		public ObjectLogicAnimGraph(Func<IEnumerator, Coroutine> customStartCoroutine, Action<Coroutine> customStopCoroutine, DirectorUpdateMode updateMode)
		{
			((ObjectLogicAnimGraph)(this)).CustomStartCoroutine = (Func<IEnumerator, Coroutine>)(customStartCoroutine);
			((ObjectLogicAnimGraph)(this)).CustomStopCoroutine = (Action<Coroutine>)(customStopCoroutine);
			_updateMode = updateMode;
		}

		private bool InitObjectAnimSystem(Animator animator)
		{
			if ((UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
			{
				return false;
			}
			StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(animator)).gameObject)).name), (string)(" InitObjectAnimSystem"))), ((0)) != 0);
			((ObjectLogicAnimGraph)(this)).ObjectAnimator = (Animator)(animator);
			if (((ObjectLogicAnimGraph)(this)).CreateObjectGraph())
			{
				((ObjectLogicAnimGraph)(this)).UpdateObjectGraph((1E-06f));
				return true;
			}
			return false;
		}

		private bool CreateObjectGraph()
		{
			if ((UnityEngine.Object)(((ObjectLogicAnimGraph)(this)).ObjectAnimator) == (UnityEngine.Object)(null))
			{
				return false;
			}
			StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(((ObjectLogicAnimGraph)(this)).ObjectAnimator)).gameObject)).name), (string)(" CreateObjectGraph"))), ((0)) != 0);
			((ObjectLogicAnimGraph)(this)).LogicObjectAnimOutput = (LogicAnimOutputNode)(new LogicAnimOutputNode(((UnityEngine.Object)(((UnityEngine.Component)(((ObjectLogicAnimGraph)(this)).ObjectAnimator)).gameObject)).name, ((ObjectLogicAnimGraph)(this)).ObjectAnimator, _updateMode));
			_objectSubGraph = new SimpleAnimTransSubGraph(((ObjectLogicAnimGraph)(this)).CustomStartCoroutine, ((ObjectLogicAnimGraph)(this)).CustomStopCoroutine);
			((SimpleAnimTransSubGraph)(_objectSubGraph)).Build((LogicAnimOutputNode)(((ObjectLogicAnimGraph)(this)).LogicObjectAnimOutput), (string)(null));
			((LogicAnimOutputNode)(((ObjectLogicAnimGraph)(this)).LogicObjectAnimOutput)).SetRootNode((LogicAnimBaseNode)(((SimpleAnimTransSubGraph)(_objectSubGraph)).RootNode));
			_objectGraphCreated = true;
			return true;
		}

		public void DestroyObjectGraph()
		{
			_objectGraphCreated = false;
			SimpleAnimTransSubGraph objectSubGraph = _objectSubGraph;
			if (objectSubGraph != null)
			{
				((SimpleAnimTransSubGraph)(objectSubGraph)).Destroy();
			}
			_objectSubGraph = null;
			if (((ObjectLogicAnimGraph)(this)).LogicObjectAnimOutput != null)
			{
				((LogicAnimOutputNode)(((ObjectLogicAnimGraph)(this)).LogicObjectAnimOutput)).Destroy();
			}
			((ObjectLogicAnimGraph)(this)).LogicObjectAnimOutput = (LogicAnimOutputNode)(null);
		}

		public void TransObjectAnim(Animator animator, SimplePerformConfigMeta performConfig, bool evaluateImmediately)
		{
			if (!(UnityEngine.Object)(animator) == (UnityEngine.Object)(null) && !(UnityEngine.Object)(performConfig.animationClip) == (UnityEngine.Object)(null))
			{
				StoryDebug.Log((string)(StoryFlowStringUtility.Concat((string)(((UnityEngine.Object)(((UnityEngine.Component)(animator)).gameObject)).name), (string)(" TransObjectAnim startTime: "), (performConfig.startCutTime))), ((0)) != 0);
				((Animator)(animator)).runtimeAnimatorController = (RuntimeAnimatorController)(null);
				if (((ObjectLogicAnimGraph)(this)).ObjectAnimGraphValid() || ((ObjectLogicAnimGraph)(this)).InitObjectAnimSystem((Animator)(animator)))
				{
					((SimpleAnimTransSubGraph)(_objectSubGraph)).Trans((SimplePerformConfigMeta)(performConfig), ((evaluateImmediately ? ((byte)1) : ((byte)0))) != 0, ((evaluateImmediately ? ((byte)1) : ((byte)0))) != 0);
				}
			}
		}

		public void EvaluateDirty(bool force)
		{
			if (force || (((ObjectLogicAnimGraph)(this)).LogicObjectAnimOutput != null && ((LogicAnimOutputNode)(((ObjectLogicAnimGraph)(this)).LogicObjectAnimOutput)).IsDirty))
			{
				((ObjectLogicAnimGraph)(this)).UpdateObjectGraph((0f));
				if (((ObjectLogicAnimGraph)(this)).LogicObjectAnimOutput != null && ((ObjectLogicAnimGraph)(this)).ObjectAnimGraphValid())
				{
					((LogicAnimOutputNode)(((ObjectLogicAnimGraph)(this)).LogicObjectAnimOutput)).Evaluate((0f));
				}
			}
		}

		public void MarkOutputDirty()
		{
			if (((ObjectLogicAnimGraph)(this)).LogicObjectAnimOutput != null)
			{
				((LogicAnimOutputNode)(((ObjectLogicAnimGraph)(this)).LogicObjectAnimOutput)).IsDirty = ((1)) != 0;
			}
		}

		public void UpdateObjectGraph(float deltaTime = 1E-06f)
		{
			if (!((ObjectLogicAnimGraph)(this)).ObjectAnimGraphValid())
			{
				if (_objectGraphCreated)
				{
					((ObjectLogicAnimGraph)(this)).DestroyObjectGraph();
				}
			}
			else
			{
				((SimpleAnimTransSubGraph)(_objectSubGraph)).Update((deltaTime));
			}
		}

		public bool ObjectAnimGraphValid()
		{
			if (_objectGraphCreated && _objectSubGraph != null && ((SimpleAnimTransSubGraph)(_objectSubGraph)).IsValid && ((ObjectLogicAnimGraph)(this)).LogicObjectAnimOutput != null && ((LogicAnimOutputNode)(((ObjectLogicAnimGraph)(this)).LogicObjectAnimOutput)).RootNode != null)
			{
				return (UnityEngine.Object)(((ObjectLogicAnimGraph)(this)).ObjectAnimator) != (UnityEngine.Object)(null);
			}
			return false;
		}
	}
}
