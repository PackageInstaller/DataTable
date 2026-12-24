namespace VGame.Mono.Graphics
{
	public readonly struct SkillOutlineColorBinding(string meshName, int channel, int slotMask)
	{
		public readonly string meshName = meshName;

		public readonly int channel = channel;

		public readonly int slotMask = slotMask;
	}
}
