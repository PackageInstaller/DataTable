using System;

namespace Lens;

[Serializable]
public class CdnTokenResponse
{
	public int code;

	public string message;

	public long timestamp;

	public string extra;

	public string api;

	public CdnTokenRspData data;
}
