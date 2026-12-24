namespace VGame.Mono.Graphics
{
	public sealed class SkillOutlineColorBank
	{
		public const int Capacity = 12;

		public readonly CharacterOutlineColorKeyChannel m0 = new CharacterOutlineColorKeyChannel();

		public readonly CharacterOutlineColorKeyChannel m1 = new CharacterOutlineColorKeyChannel();

		public readonly CharacterOutlineColorKeyChannel m2 = new CharacterOutlineColorKeyChannel();

		public readonly CharacterOutlineColorKeyChannel m3 = new CharacterOutlineColorKeyChannel();

		public readonly CharacterOutlineColorKeyChannel m4 = new CharacterOutlineColorKeyChannel();

		public readonly CharacterOutlineColorKeyChannel m5 = new CharacterOutlineColorKeyChannel();

		public readonly CharacterOutlineColorKeyChannel m6 = new CharacterOutlineColorKeyChannel();

		public readonly CharacterOutlineColorKeyChannel m7 = new CharacterOutlineColorKeyChannel();

		public readonly CharacterOutlineColorKeyChannel m8 = new CharacterOutlineColorKeyChannel();

		public readonly CharacterOutlineColorKeyChannel m9 = new CharacterOutlineColorKeyChannel();

		public readonly CharacterOutlineColorKeyChannel m10 = new CharacterOutlineColorKeyChannel();

		public readonly CharacterOutlineColorKeyChannel m11 = new CharacterOutlineColorKeyChannel();

		private readonly CharacterOutlineColorKeyChannel[] _byIndex;

		public SkillOutlineColorBank()
		{
			CharacterOutlineColorKeyChannel[] array = new CharacterOutlineColorKeyChannel[12];
			array[0] = m0;
			array[1] = m1;
			array[2] = m2;
			array[3] = m3;
			array[4] = m4;
			array[5] = m5;
			array[6] = m6;
			array[7] = m7;
			array[8] = m8;
			array[9] = m9;
			array[10] = m10;
			array[11] = m11;
			_byIndex = array;
		}

		public CharacterOutlineColorKeyChannel Get(int index)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((uint)index >= (uint)_byIndex.Length)
					{
						return null;
					}
					break;
				case 0:
					return _byIndex[index];
				}
				num = 0;
			}
		}
	}
}
