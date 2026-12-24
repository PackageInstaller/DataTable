namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	[CreateAssetMenu(fileName = "MagicClothSetting", menuName = "性能分级配置文件/MagicClothSetting", order = 1)]
	public class MagicClothSetting : BattleCustomSetting<MagicClothSettingPair, MagicClothSettingData>
	{
		public MagicClothSettingData data;

		public override string showName => ((PerformanceType)ExprUtility.Add((-201418147), (201418157))/*cast due to constrained. prefix*/).ToString();

		public MagicClothSetting()
		{
			MagicClothSettingPair[] array = new MagicClothSettingPair[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = new MagicClothSettingPair
			{
				level = (PerformanceLevel)ExprUtility.Add((2018297415), (-2018297411)),
				data = new MagicClothSettingData((byte)(1) != 0, 90, 3)
			};
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = new MagicClothSettingPair
			{
				level = (PerformanceLevel)3,
				data = new MagicClothSettingData((byte)(1) != 0, 60, 2)
			};
			array[2] = new MagicClothSettingPair
			{
				level = (PerformanceLevel)2,
				data = new MagicClothSettingData((byte)(1) != 0, 45, 2)
			};
			array[3] = new MagicClothSettingPair
			{
				level = (PerformanceLevel)ExprUtility.Xor((-2097817526), (-2097817525)),
				data = new MagicClothSettingData((byte)(1) != 0, 0x23965891 ^ 597055631, ExprUtility.Xor((-2097817526), (-2097817525)))
			};
			array[ExprUtility.Add((2018297415), (-2018297411))] = new MagicClothSettingPair
			{
				level = (PerformanceLevel)ExprUtility.Multiply((-1691519837), (0)),
				data = new MagicClothSettingData((byte)(0) != 0, ExprUtility.Xor((597055633), (597055631)), 1)
			};
			_settingPairs = array;
		}

		public unsafe override bool ApplyCustomSettingLevel(PerformanceLevel keyLevel)
		{
			int num = 0;
			MagicClothSettingData magicClothSettingData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				default:
					num = (((CustomSetting<MagicClothSettingPair, MagicClothSettingData>)(this)).TryGetData((PerformanceLevel)((int)keyLevel), out *(MagicClothSettingData*)((UIntPtr)(&magicClothSettingData))) ? 3 : 1);
					break;
				case 3:
					num = (magicClothSettingData.enable ? 2 : 4);
					break;
				case 4:
					MagicaManager.simulationEnabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return (byte)(1) != 0;
				case 2:
					MagicaManager.simulationEnabled = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					MagicaManager.SetSimulationFrequency((magicClothSettingData.simulationFrequency));
					MagicaManager.SetMaxSimulationCountPerFrame((magicClothSettingData.maxSimulationCountPerFrame));
					return (byte)(1) != 0;
				}
			}
		}
	}
}
