namespace VGame.Battle.Model.EventDef
{
	public struct Evt_SystemDomainBGM
	{
		public cfg.SysCommon.ESystemDomainType PrevDomain;

		public cfg.SysCommon.ESystemDomainType NextDomain;

		public cfg.common.ESceneType ExitingSceneType;

		public AudioSignal Signal;
	}
}
