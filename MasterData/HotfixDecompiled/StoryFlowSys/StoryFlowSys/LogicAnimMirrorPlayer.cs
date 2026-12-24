namespace StoryFlowSys
{
	public class LogicAnimMirrorPlayer
	{
		public readonly LogicAnimPlayNode PlayNode;

		public readonly LogicMirrorNode MirrorNode;

		public LogicAnimMirrorPlayer(LogicAnimOutputNode outputNode, MirrorBoneSet mirrorBones)
		{
			MirrorNode = new LogicMirrorNode(outputNode, mirrorBones);
			PlayNode = new LogicAnimPlayNode(outputNode);
			((LogicMirrorNode)(MirrorNode)).SetChildNode((LogicAnimBaseNode)(PlayNode));
		}

		public void SetAnimationClip(AnimationClip clip, float startTime, float endTime, bool isLoop, bool isMirror)
		{
			((LogicAnimPlayNode)(PlayNode)).SetAnimationClip((AnimationClip)(clip), (startTime), (endTime), ((isLoop ? ((byte)1) : ((byte)0))) != 0);
			((LogicMirrorNode)(MirrorNode)).SetMirror(((isMirror ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SetAnimationClip(AnimationClip clip, float startTime, float endTime)
		{
			((LogicAnimPlayNode)(PlayNode)).SetAnimationClip((AnimationClip)(clip), (startTime), (endTime));
			((LogicMirrorNode)(MirrorNode)).SetMirror(((0)) != 0);
		}

		public void SetAnimationClip(AnimationClip clip)
		{
			((LogicAnimPlayNode)(PlayNode)).SetAnimationClip((AnimationClip)(clip));
			((LogicMirrorNode)(MirrorNode)).SetMirror(((0)) != 0);
		}

		public AnimationClip GetAnimationClip()
		{
			return ((LogicAnimPlayNode)(PlayNode)).GetAnimationClip();
		}

		public float GetTime()
		{
			return ((LogicAnimPlayNode)(PlayNode)).GetTime();
		}

		public void SetTime(float time)
		{
			((LogicAnimPlayNode)(PlayNode)).SetTime((time));
		}

		public void SetLoop(bool isLoop)
		{
			((LogicAnimPlayNode)(PlayNode)).SetLoop(((isLoop ? ((byte)1) : ((byte)0))) != 0);
		}

		public bool GetLoop()
		{
			return ((LogicAnimPlayNode)(PlayNode)).GetLoop();
		}

		public void SetMirror(bool isMirror)
		{
			((LogicMirrorNode)(MirrorNode)).SetMirror(((isMirror ? ((byte)1) : ((byte)0))) != 0);
		}

		public bool GetMirror()
		{
			return ((LogicMirrorNode)(MirrorNode)).GetMirror();
		}

		public void Pause()
		{
			((LogicAnimPlayNode)(PlayNode)).Pause();
		}

		public void Play()
		{
			((LogicAnimPlayNode)(PlayNode)).Play();
		}

		public void AddLogicEvent(Action callback, List<float> times)
		{
			((LogicAnimPlayNode)(PlayNode)).AddLogicEvent((Action)(callback), (List<float>)(times));
		}

		public void ClearLogicEvent()
		{
			((LogicAnimPlayNode)(PlayNode)).ClearLogicEvent();
		}

		public LogicAnimMirrorPlayer SetNodeName(string name)
		{
			((LogicAnimBaseNode)(MirrorNode)).SetNodeName((string)(StoryFlowStringUtility.Concat((string)(name), (string)("-镜像"))));
			((LogicAnimBaseNode)(PlayNode)).SetNodeName((string)(name));
			return this;
		}
	}
}
