namespace VGame.Mono.Graphics
{
	public readonly struct SkillOverlayIgnoreBinding(string meshName, int channel)
	{
		public readonly string meshName = meshName;

		public readonly int channel = channel;
	}
}
