namespace VGame.Model
{
	[ComponentOf(typeof(SystemDomainComponent))]
	[SystemDomainMainComponent(ESystemDomainType.Settings)]
	public class SettingsComponent : Entity, IAwake, IReset
	{
		public const float AutoSaveInterval = 3f;

		public bool SliderValueChanged { get; set; }

		public float LastDirtyTime { get; set; }

		public SettingsData SettingsData { get; set; }
	}
}
