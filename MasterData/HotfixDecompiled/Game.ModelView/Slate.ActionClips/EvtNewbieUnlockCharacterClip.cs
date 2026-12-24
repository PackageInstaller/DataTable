namespace Slate.ActionClips
{
	[Name("派发事件/序章解锁角色(Evt_NewbieUnlockCharacter)")]
	[Attachable(new System.Type[] { typeof(EventTrack) })]
	public class EvtNewbieUnlockCharacterClip : DispatchEventClip<Evt_NewbieUnlockCharacter>
	{
		protected override void Dispatch()
		{
			((SkipMgr)(YIUIFramework.Singleton<SkipMgr>.Inst)).CloseSkip();
			((DispatchEventClip<Evt_NewbieUnlockCharacter>)(this)).Dispatch();
		}
	}
}
