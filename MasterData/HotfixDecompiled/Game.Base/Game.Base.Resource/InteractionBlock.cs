namespace Game.Base.Resource
{
	public static class InteractionBlock
	{
		private static Func<IInteractionBlockScope> _provider;

		public static void Register(Func<IInteractionBlockScope> provider)
		{
			_provider = provider;
		}

		public static IInteractionBlockScope Acquire()
		{
			int num = 2;
			Func<IInteractionBlockScope> func = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return null;
				case 1:
					return func();
				}
				Func<IInteractionBlockScope> provider = _provider;
				if (provider == null)
				{
					func = provider;
					num = 0;
				}
				else
				{
					func = provider;
					num = 1;
				}
			}
		}
	}
}
