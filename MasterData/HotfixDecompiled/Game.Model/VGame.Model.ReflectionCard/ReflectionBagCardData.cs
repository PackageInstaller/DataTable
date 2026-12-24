namespace VGame.Model.ReflectionCard
{
	public class ReflectionBagCardData : ReflectionBriefCardData
	{
		public string Name;

		public int State;

		public int Score;

		public int Cost;

		public bool OriginInBag;

		public ReflectionBagCardData Clone()
		{
			return (ReflectionBagCardData)MemberwiseClone();
		}

		public void SetData(cfg.Board.CChess other)
		{
			switch (0)
			{
			default:
			{
				Name = ((cfg.Board.CChess)(other)).Name;
				List<cfg.Board.CChessLevel>.Enumerator enumerator = ((cfg.Board.CChess)(other)).LevelList.GetEnumerator();
				try
				{
					cfg.Board.CChessLevel current = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							case 1:
								Cost = ((cfg.Board.CChessLevel)(current)).EnergyCost;
								break;
							default:
								current = enumerator.Current;
								if (ExprUtility.Subtract((Level), (1)) == ((cfg.Board.CChessLevel)(current)).ChessLevel)
								{
									num = 1;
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
