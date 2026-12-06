public class KKNGMHOHAHG : global::ACIGHLFFJGI<KJODNOPNGKC>
{
	private uint GLMHFKJLMDP;

	public string MOLMKCBPIAH
	{
		get
		{
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
			if (dataById != null)
			{
				return dataById.LOFOELMBDBM.EFBNCCHMFCE;
			}
			return string.Empty;
		}
	}

	public bool NHJEPJPHBEB(KJODNOPNGKC OEDJAIAEONJ)
	{
		FJKIKMIMGEN dataById = LKPKEOCIFAI.GPGNAHINOGI.GetDataById(OEDJAIAEONJ.DMLAAAJAFLL.KCLMEGHNBAH);
		if (dataById != null)
		{
			return dataById.KOPEKKOAHAD == GLMHFKJLMDP;
		}
		return false;
	}

	public KKNGMHOHAHG(uint GLMHFKJLMDP)
	{
		this.GLMHFKJLMDP = GLMHFKJLMDP;
	}
}
