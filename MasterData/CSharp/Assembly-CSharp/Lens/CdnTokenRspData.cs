using System;

namespace Lens;

[Serializable]
public class CdnTokenRspData
{
	public TencentSts tc;

	public AwsPresign aws;
}
