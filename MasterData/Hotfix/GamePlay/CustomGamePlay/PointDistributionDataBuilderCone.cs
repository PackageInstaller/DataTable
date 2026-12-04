namespace CustomGamePlay;

public class PointDistributionDataBuilderCone : PointDistributionDataBuilder
{
	public PointDistributionDataCone DataCone;

	public override void TransferData(ref FPointDistributionDataBuildParam buildParam)
	{
		base.TransferData(ref buildParam);
		DataCone = (PointDistributionDataCone)Data;
	}

	public override void ProcessParamA(ref FPointDistributionDataBuildParam buildParam)
	{
	}

	public override void ProcessParamB(ref FPointDistributionDataBuildParam buildParam)
	{
	}

	public override void ProcessParamC(ref FPointDistributionDataBuildParam buildParam)
	{
	}

	public override void ProcessParamD(ref FPointDistributionDataBuildParam buildParam)
	{
	}
}
