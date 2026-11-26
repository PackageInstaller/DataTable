namespace Azur.Gameplay.AssetLoadTest;

public class LoadTestConst
{
	public enum AssetsType
	{
		None = 0,
		Prefab = 1,
		ScriptObj = 2,
		Timeline = 4
	}

	public enum EAssetsLoadTestType
	{
		UseAssetType,
		UseAssetPath
	}

	public enum AssetsStage
	{
		NotLoad,
		Loading,
		LoadDone,
		UnLoading
	}

	public struct SingleData
	{
		public bool scucess;

		public float cost;

		public float instantialCost;
	}

	public enum RecoderDataType
	{
		Index,
		Address,
		FileSize,
		LoadCostMax,
		LoadCostMin,
		LoadCostAver
	}

	public enum TestOrderStrategy
	{
		InOrder,
		Shuffle
	}

	public enum TestLoadStrategy
	{
		AzurAssetsAsync
	}
}
