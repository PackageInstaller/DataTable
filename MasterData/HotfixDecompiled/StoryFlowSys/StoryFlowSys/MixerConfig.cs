namespace StoryFlowSys
{
	public class MixerConfig
	{
		private int _layerNum;

		public readonly bool IsDynamicMixer;

		public int LayerNum
		{
			get
			{
				return _layerNum;
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (IsDynamicMixer)
						{
							break;
						}
						return;
					case 0:
						_layerNum = value;
						return;
					}
					num = 0;
				}
			}
		}

		public MixerConfig(int layerNum, bool isDynamicMixer)
		{
			_layerNum = layerNum;
			IsDynamicMixer = isDynamicMixer;
		}
	}
}
