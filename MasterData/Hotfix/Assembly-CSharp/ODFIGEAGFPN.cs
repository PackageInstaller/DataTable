public class ODFIGEAGFPN : global::ACIGHLFFJGI<KJODNOPNGKC>
{
	private uint APHNAKNEGED;

	public string MOLMKCBPIAH
	{
		get
		{
			IANFKFLLLAJ dataById = LKPKEOCIFAI.ONDECJDPHJB.GetDataById(APHNAKNEGED);
			if (dataById != null)
			{
				return dataById.PILCIILECJM.EFBNCCHMFCE;
			}
			return string.Empty;
		}
	}

	public ODFIGEAGFPN(uint APHNAKNEGED)
	{
		this.APHNAKNEGED = APHNAKNEGED;
	}

	public bool NHJEPJPHBEB(KJODNOPNGKC OEDJAIAEONJ)
	{
		FJKIKMIMGEN dataById = LKPKEOCIFAI.GPGNAHINOGI.GetDataById(OEDJAIAEONJ.DMLAAAJAFLL.KCLMEGHNBAH);
		if (dataById != null)
		{
			return dataById.OBMOLPPDAGM == APHNAKNEGED;
		}
		return false;
	}
}
