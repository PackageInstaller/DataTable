namespace StoryFlowSys
{
	[ExecuteAlways]
	public class LogicAnimPlayNode : LogicAnimBaseNode
	{
		public AnimationClipPlayable ClipPlayable;

		private float _playTime;

		private readonly List<LogicAnimEvent> _logicEvents = new List<LogicAnimEvent>();

		private float _prevClipPlayTime;

		public bool ClipFromConfig { get; set; }

		public float ClipPlayTime { get; private set; }

		public bool IsPause { get; private set; }

		public LogicAnimPlayNode(LogicAnimOutputNode outputNode, AnimationClip clip = null)
		{
			OwnerOutput = outputNode;
			((LogicAnimBaseNode)(this)).Description = (NodeDescription)(new NodeDescription(LogicNodeType.AnimPlayerNode, clip));
			Children = null;
		}

		public void SetAnimationClip(AnimationClip clip)
		{
			((LogicAnimPlayNode)(this)).ApplyClip((AnimationClip)(clip), (0f), ((UnityEngine.Object)(clip) != (UnityEngine.Object)(null) ? ((AnimationClip)(clip)).length : 0f), ((0)) != 0);
		}

		public void SetAnimationClip(AnimationClip clip, float startTime, float endTime)
		{
			((LogicAnimPlayNode)(this)).ApplyClip((AnimationClip)(clip), (startTime), (endTime), ((0)) != 0);
		}

		public void SetAnimationClip(AnimationClip clip, float startTime, float endTime, bool isLoop)
		{
			((LogicAnimPlayNode)(this)).ApplyClip((AnimationClip)(clip), (startTime), (endTime), ((isLoop ? ((byte)1) : ((byte)0))) != 0);
		}

		private unsafe void ApplyClip(AnimationClip clip, float startTime, float endTime, bool isLoop)
		{
			if (!(UnityEngine.Object)(clip) == (UnityEngine.Object)(null) && ((LogicAnimBaseNode)(this)).Description != null && ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg != null)
			{
				if ((ClipPlayable).IsValid() && (UnityEngine.Object)(((AnimationClipPlayable*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ClipPlayable)))->GetAnimationClip()) != (UnityEngine.Object)(clip))
				{
					((LogicAnimBaseNode)(this)).DoUnBind((LogicAnimOutputNode)(OwnerOutput));
					((LogicAnimBaseNode)(this)).ResetBindingState();
				}
				((LogicAnimPlayNode)(this)).ClearLogicEvent();
				((ClipConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg)).SetAnimationClip((AnimationClip)(clip));
				((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg.StartTime = Mathf.Clamp((startTime), (0f), (((AnimationClip)(clip)).length));
				((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg.EndTime = Mathf.Clamp((endTime), (((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg.StartTime), (((AnimationClip)(clip)).length));
				((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg.IsLoop = isLoop;
				_playTime = 0f;
				_prevClipPlayTime = 0f;
				((LogicAnimBaseNode)(this)).MarkDirty();
			}
		}

		public void ClearAnimationClip()
		{
			if ((ClipPlayable).IsValid())
			{
				((LogicAnimBaseNode)(this)).DoUnBind((LogicAnimOutputNode)(OwnerOutput));
			}
			((ClipConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg)).SetAnimationClip((AnimationClip)(null));
			((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg.StartTime = 0f;
			((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg.EndTime = float.PositiveInfinity;
			((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg.IsLoop = false;
			_playTime = 0f;
			((LogicAnimPlayNode)(this)).ClipPlayTime = (0f);
			_prevClipPlayTime = 0f;
			((LogicAnimPlayNode)(this)).ClearLogicEvent();
			((LogicAnimBaseNode)(this)).ResetBindingState();
		}

		public override void ResetSessionState()
		{
			if (!((LogicAnimPlayNode)(this)).ClipFromConfig)
			{
				((LogicAnimPlayNode)(this)).ClearAnimationClip();
				((LogicAnimPlayNode)(this)).IsPause = ((0)) != 0;
				return;
			}
			AnimationClip animationClip = ((LogicAnimPlayNode)(this)).GetAnimationClip();
			((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg.StartTime = 0f;
			((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg.EndTime = ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null) ? ((AnimationClip)(animationClip)).length : float.PositiveInfinity);
			((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg.IsLoop = false;
			_playTime = 0f;
			((LogicAnimPlayNode)(this)).ClipPlayTime = (0f);
			_prevClipPlayTime = 0f;
			((LogicAnimBaseNode)(this)).MarkDirty();
		}

		public void AddLogicEvent(Action callback, List<float> times)
		{
			if (callback != null && times != null && times.Count > 0)
			{
				_logicEvents.Add(new LogicAnimEvent(callback, times));
			}
		}

		public void RemoveLogicEvent(Action callback)
		{
			_logicEvents.RemoveAll((LogicAnimEvent animEvent) => animEvent.Callback == callback);
		}

		public void ClearLogicEvent()
		{
			_logicEvents.Clear();
		}

		private void TriggerLogicEvent()
		{
			float prevClipPlayTime = _prevClipPlayTime;
			float num = (_prevClipPlayTime = ((LogicAnimPlayNode)(this)).ClipPlayTime);
			if (_logicEvents.Count == 0)
			{
				return;
			}
			bool flag = num < prevClipPlayTime;
			for (int i = 0; i < _logicEvents.Count; i++)
			{
				LogicAnimEvent logicAnimEvent = _logicEvents[i];
				List<float> times = logicAnimEvent.Times;
				for (int j = 0; j < times.Count; j++)
				{
					float num2 = times[j];
					bool num3;
					if (!flag)
					{
						if (!(num2 > prevClipPlayTime))
						{
							continue;
						}
						num3 = num2 <= num;
					}
					else
					{
						if (num2 <= num)
						{
							goto IL_007c;
						}
						num3 = num2 > prevClipPlayTime;
					}
					if (!num3)
					{
						continue;
					}
					goto IL_007c;
					IL_007c:
					logicAnimEvent.Callback();
				}
			}
		}

		public AnimationClip GetAnimationClip()
		{
			if (((LogicAnimBaseNode)(this)).Description == null || ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg == null)
			{
				return null;
			}
			return ((ClipConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg)).AnimationClip;
		}

		public void SetTime(float time)
		{
			float num = Mathf.Clamp((time), (((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg.StartTime), (((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg.EndTime));
			float num2 = num - ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg.StartTime;
			if (_playTime != num2 || ((LogicAnimPlayNode)(this)).ClipPlayTime != num)
			{
				_playTime = num2;
				((LogicAnimPlayNode)(this)).ClipPlayTime = (num);
				_prevClipPlayTime = num;
				((LogicAnimBaseNode)(this)).MarkDirty();
			}
		}

		public float GetTime()
		{
			return ((LogicAnimPlayNode)(this)).ClipPlayTime;
		}

		public void SetLoop(bool isLoop)
		{
			if (((LogicAnimBaseNode)(this)).Description != null && ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg != null && ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg.IsLoop != isLoop)
			{
				((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg.IsLoop = isLoop;
				((LogicAnimBaseNode)(this)).MarkDirty();
			}
		}

		public bool GetLoop()
		{
			if (((LogicAnimBaseNode)(this)).Description == null || ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg == null)
			{
				return false;
			}
			return ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg.IsLoop;
		}

		public void Pause()
		{
			if (!((LogicAnimPlayNode)(this)).IsPause || ((ClipPlayable).IsValid() && (ClipPlayable).GetPlayState() != PlayState.Paused))
			{
				((LogicAnimPlayNode)(this)).IsPause = ((1)) != 0;
				if ((ClipPlayable).IsValid())
				{
					(ClipPlayable).Pause();
				}
				((LogicAnimBaseNode)(this)).MarkDirty();
			}
		}

		public void Play()
		{
			if (((LogicAnimPlayNode)(this)).IsPause || ((ClipPlayable).IsValid() && (ClipPlayable).GetPlayState() != PlayState.Playing))
			{
				((LogicAnimPlayNode)(this)).IsPause = ((0)) != 0;
				if ((ClipPlayable).IsValid())
				{
					(ClipPlayable).Play();
				}
				((LogicAnimBaseNode)(this)).MarkDirty();
			}
		}

		protected override void DoMove(float deltaTime)
		{
			if (((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg != null && !(UnityEngine.Object)(((ClipConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg)).AnimationClip) == (UnityEngine.Object)(null))
			{
				if (!((LogicAnimPlayNode)(this)).IsPause)
				{
					_playTime += deltaTime;
				}
				if (((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg.IsLoop)
				{
					int num = Mathf.FloorToInt((_playTime / ((AnimationClip)(((ClipConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg)).AnimationClip)).length));
					((LogicAnimPlayNode)(this)).ClipPlayTime = (_playTime - (float)num * ((AnimationClip)(((ClipConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg)).AnimationClip)).length);
				}
				else
				{
					((LogicAnimPlayNode)(this)).ClipPlayTime = (Mathf.Clamp((_playTime + ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg.StartTime), (((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg.StartTime), (((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg.EndTime)));
				}
				((LogicAnimPlayNode)(this)).TriggerLogicEvent();
			}
		}

		protected unsafe override bool DoBind(LogicAnimOutputNode outputNode)
		{
			PlayableGraph playableGraph = ((LogicAnimOutputNode)(outputNode)).Graph;
			if (!((PlayableGraph*)((nint)(&playableGraph)))->IsValid() || ((LogicAnimBaseNode)(this)).Description == null || ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg == null)
			{
				return false;
			}
			if (Parent == null)
			{
				return false;
			}
			ClipPlayable = StoryFlowAnimFuncManager.CreateAnimPlayerNode((((LogicAnimOutputNode)(outputNode)).Graph), (AnimationClip)(((ClipConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg)).AnimationClip));
			((AnimationClipPlayable*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ClipPlayable)))->SetApplyPlayableIK(((1)) != 0);
			((AnimationClipPlayable*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ClipPlayable)))->SetApplyFootIK(((1)) != 0);
			if (((LogicAnimPlayNode)(this)).IsPause)
			{
				(ClipPlayable).Pause();
			}
			((LogicAnimBaseNode)(this)).RefreshNodeNameToOutput();
			switch (((LogicAnimBaseNode)(Parent)).Description.NodeType)
			{
			case LogicNodeType.OutputNode:
				if (!(Parent is LogicAnimOutputNode logicAnimOutputNode))
				{
					return false;
				}
				(((LogicAnimOutputNode)(logicAnimOutputNode)).Output).SetSourcePlayable((ClipPlayable));
				break;
			case LogicNodeType.AnimLayerMixerNode:
				if (!(Parent is LogicAnimLayerMixerNode logicAnimLayerMixerNode) || !(logicAnimLayerMixerNode.LayerMixerPlayable).IsValid())
				{
					return false;
				}
				StoryFlowAnimFuncManager.ConnectAnimPlayerToLayerMixer((((LogicAnimOutputNode)(outputNode)).Graph), (logicAnimLayerMixerNode.LayerMixerPlayable), (ClipPlayable), (((LogicAnimBaseNode)(this)).LayerIndex));
				StoryFlowAnimFuncManager.SetLayerMixerLayerAddictive((logicAnimLayerMixerNode.LayerMixerPlayable), (((LogicAnimBaseNode)(this)).LayerIndex), ((((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).IsAdditive ? ((byte)1) : ((byte)0))) != 0);
				if ((UnityEngine.Object)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Mask) != (UnityEngine.Object)(null))
				{
					StoryFlowAnimFuncManager.SetLayerMixerLayerAvatarMask((logicAnimLayerMixerNode.LayerMixerPlayable), (((LogicAnimBaseNode)(this)).LayerIndex), (AvatarMask)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Mask));
				}
				break;
			case LogicNodeType.AnimMixerNode:
				if (!(Parent is LogicAnimMixerNode logicAnimMixerNode) || !(logicAnimMixerNode.MixerPlayable).IsValid())
				{
					return false;
				}
				StoryFlowAnimFuncManager.ConnectAnimPlayerToMixer((((LogicAnimOutputNode)(outputNode)).Graph), (logicAnimMixerNode.MixerPlayable), (ClipPlayable), (((LogicAnimBaseNode)(this)).LayerIndex));
				break;
			case LogicNodeType.AnimMirrorNode:
				if (!(Parent is LogicMirrorNode logicMirrorNode) || !(logicMirrorNode.MirrorPlayable).IsValid())
				{
					return false;
				}
				StoryFlowAnimFuncManager.ConnectAnimPlayerToMirrorNode((((LogicAnimOutputNode)(outputNode)).Graph), (logicMirrorNode.MirrorPlayable), (ClipPlayable));
				break;
			case LogicNodeType.AnimPlayerNode:
				return false;
			case LogicNodeType.AnimatorControllerNode:
				return false;
			case LogicNodeType.None:
				return false;
			default:
				return false;
			}
			return true;
		}

		protected unsafe override bool DoUnBind(LogicAnimOutputNode outputNode)
		{
			PlayableGraph playableGraph = ((LogicAnimOutputNode)(outputNode)).Graph;
			if (!((PlayableGraph*)((nint)(&playableGraph)))->IsValid())
			{
				return false;
			}
			bool result = ((LogicAnimPlayNode)(this)).DisconnectFromParent((LogicAnimOutputNode)(outputNode));
			_playTime = 0f;
			((LogicAnimPlayNode)(this)).ClipPlayTime = (0f);
			_prevClipPlayTime = 0f;
			if ((ClipPlayable).IsValid())
			{
				((LogicAnimBaseNode)(this)).RemoveNodeNameFromOutput();
				StoryFlowAnimFuncManager.DestoryNode((((LogicAnimOutputNode)(outputNode)).Graph), ((Playable)(ClipPlayable)));
			}
			return result;
		}

		private bool DisconnectFromParent(LogicAnimOutputNode outputNode)
		{
			if (Parent == null)
			{
				return false;
			}
			switch (((LogicAnimBaseNode)(Parent)).Description.NodeType)
			{
			case LogicNodeType.AnimLayerMixerNode:
				if (!(Parent is LogicAnimLayerMixerNode logicAnimLayerMixerNode) || !(logicAnimLayerMixerNode.LayerMixerPlayable).IsValid())
				{
					return false;
				}
				StoryFlowAnimFuncManager.DisconnectLayerMixerLayer((((LogicAnimOutputNode)(outputNode)).Graph), (logicAnimLayerMixerNode.LayerMixerPlayable), (((LogicAnimBaseNode)(this)).LayerIndex));
				break;
			case LogicNodeType.AnimMixerNode:
				if (!(Parent is LogicAnimMixerNode logicAnimMixerNode) || !(logicAnimMixerNode.MixerPlayable).IsValid())
				{
					return false;
				}
				StoryFlowAnimFuncManager.DisconnectMixerLayer((((LogicAnimOutputNode)(outputNode)).Graph), (logicAnimMixerNode.MixerPlayable), (((LogicAnimBaseNode)(this)).LayerIndex));
				break;
			case LogicNodeType.AnimPlayerNode:
				return false;
			case LogicNodeType.AnimatorControllerNode:
				return false;
			case LogicNodeType.None:
				return false;
			default:
				return false;
			case LogicNodeType.OutputNode:
			case LogicNodeType.AnimMirrorNode:
				break;
			}
			return true;
		}

		protected unsafe override bool DoCast(LogicAnimOutputNode outputNode)
		{
			PlayableGraph playableGraph = ((LogicAnimOutputNode)(outputNode)).Graph;
			if (!((PlayableGraph*)((nint)(&playableGraph)))->IsValid() || !((LogicAnimBaseNode)(this)).IsValid())
			{
				return false;
			}
			if ((ClipPlayable).IsValid())
			{
				(ClipPlayable).SetTime((((LogicAnimPlayNode)(this)).ClipPlayTime));
			}
			return true;
		}

		protected override void DoDestroy()
		{
			((LogicAnimBaseNode)(this)).DoDestroy();
			if ((ClipPlayable).IsValid())
			{
				(ClipPlayable).Destroy();
			}
		}

		protected unsafe override PlayableHandle GetPlayableHandleOrDefault()
		{
			if (!(ClipPlayable).IsValid())
			{
				return default;
			}
			return ((AnimationClipPlayable*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ClipPlayable)))->GetHandle();
		}

		public override bool IsValid()
		{
			if (((LogicAnimBaseNode)(this)).IsValid())
			{
				if (Children == null && ((LogicAnimBaseNode)(this)).LayerIndex >= 0 && ((LogicAnimBaseNode)(this)).Description != null && ((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg != null && (UnityEngine.Object)(((ClipConfig)(((NodeDescription)(((LogicAnimBaseNode)(this)).Description)).Clipcfg)).AnimationClip) != (UnityEngine.Object)(null))
				{
					return (ClipPlayable).IsValid();
				}
				return false;
			}
			return false;
		}
	}
}
