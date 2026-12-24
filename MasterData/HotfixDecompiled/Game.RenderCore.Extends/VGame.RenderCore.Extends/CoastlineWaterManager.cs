namespace VGame.RenderCore.Extends
{
	public class CoastlineWaterManager
	{
		public static CoastlineWaterManager Instance;

		private readonly List<CoastlineWater> _waters = new List<CoastlineWater>();

		static CoastlineWaterManager()
		{
			if (Instance == null)
			{
				Instance = new CoastlineWaterManager();
			}
		}

		public void AddCoastlineWater(CoastlineWater item)
		{
						goto __obf_state_72_default;
			__obf_state_72_default:
				if (!(UnityEngine.Object)(item) == (UnityEngine.Object)(null))
				{
					goto __obf_state_72_1;
				}
				return;
			__obf_state_72_1:
				if (_waters.Contains(item))
				{
					return;
				}
				goto __obf_state_72_2;
			__obf_state_72_2:
				_waters.Add(item);
				return;


		}

		public void RemoveCoastlineWater(CoastlineWater item)
		{
			_waters.Remove(item);
		}

		public int GetCoastlineWaterCount()
		{
			return _waters.Count;
		}
	}
}
