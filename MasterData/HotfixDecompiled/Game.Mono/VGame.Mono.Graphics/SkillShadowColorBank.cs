namespace VGame.Mono.Graphics
{
	public sealed class SkillShadowColorBank
	{
		public const int MatIdCount = 5;

		public const int PartSlotCount = 10;

		public const int SlotCount = 20;

		public readonly SkillShadowColorGroup body = new SkillShadowColorGroup();

		public readonly SkillShadowColorGroup hair = new SkillShadowColorGroup();

		public Color Get(int slot)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((SkillShadowColorGroup)(hair)).Get((ExprUtility.Subtract((slot), (10))));
				case 2:
					return ((SkillShadowColorGroup)(body)).Get((slot));
				}
				num = ((slot >= 10) ? 1 : 2);
			}
		}

		public void Set(int slot, Color value)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((SkillShadowColorGroup)(body)).Set((slot), (value));
					return;
				default:
					num = ((slot < 10) ? 0 : 2);
					break;
				case 2:
					((SkillShadowColorGroup)(hair)).Set((slot - ExprUtility.Add((-201418147), (201418157))), (value));
					return;
				}
			}
		}
	}
}
