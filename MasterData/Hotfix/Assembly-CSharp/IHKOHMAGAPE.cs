using CommonFrameWork;

public sealed class IHKOHMAGAPE : HNFCJLGPKNG
{
	public override bool ENGPOFDJBNB(uint IHCHOJFOAAJ)
	{
		return true;
	}

	public override bool LKPGKDIIPAL(uint IHCHOJFOAAJ)
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(IHCHOJFOAAJ);
		if (oIJFLKHENML == null)
		{
			return false;
		}
		bool result = false;
		uint num = (uint)oIJFLKHENML.JJJJFNFNCAI[0];
		CFGJFMNHKLD dataById = LKPKEOCIFAI.ILGNFMPHBPM.GetDataById(num, ignoreEmpty: true);
		KDPAGOKLCAH kDPAGOKLCAH = Singleton<AccountNetCmdHandler>.Instance.BMCMJCACAKM(num);
		if (Singleton<EEDEOLNDCFF>.Instance.KPEFDDKOFMJ(IHCHOJFOAAJ))
		{
			result = kDPAGOKLCAH == null || kDPAGOKLCAH.CDBNNOBMGMK - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() <= (dataById.ICDIJIBPLFG - dataById.MKLGCENPBKL) * 24 * 3600;
		}
		return result;
	}

	public override void PNOONBJFEGM(uint IHCHOJFOAAJ)
	{
		if (!LKPGKDIIPAL(IHCHOJFOAAJ))
		{
			string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(260051);
			if (!Singleton<EEDEOLNDCFF>.Instance.KPEFDDKOFMJ(IHCHOJFOAAJ))
			{
				LMJGDLHMDPO dataById = LKPKEOCIFAI.DMMDEAKOMFH.GetDataById(26002L);
				if (dataById != null)
				{
					fCMKJABEDAA = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260019), dataById.BFMLOLHOLPC.EFBNCCHMFCE);
				}
			}
			PDOCNHDPILG.DLPJCGHFIBL(fCMKJABEDAA);
			return;
		}
		Singleton<EEDEOLNDCFF>.Instance.LELPHBHGCBL(IHCHOJFOAAJ, 1u, (int errorCode) =>
		{
			if (errorCode == -1000001)
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(260052));
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			}
		});
	}
}
