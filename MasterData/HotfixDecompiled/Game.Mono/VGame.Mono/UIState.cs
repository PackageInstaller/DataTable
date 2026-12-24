namespace VGame.Mono
{
	[Serializable]
	public class UIState
	{
		public string StateName;

		public List<UIElementState> Elements;

		public void Set()
		{
			switch (0)
			{
			default:
			{
				List<UIElementState>.Enumerator enumerator = Elements.GetEnumerator();
				try
				{
					UIElementState current = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								((UIElementState)(current)).Set();
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 2;
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}
	}
}
