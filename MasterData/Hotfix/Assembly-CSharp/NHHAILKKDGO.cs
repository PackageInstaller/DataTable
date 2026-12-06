using AVG3DSystem;
using CommonFrameWork;

public static class NHHAILKKDGO
{
	public static string GHANPBPAOJN(uint KCEEFNIBIKJ, string GGPAFFDIDKL = "")
	{
		if (AVG3DMainSystem.IMEHFOJFKKB?.AFCNKFAELJK?.AKFBPHIKGDJ == null)
		{
			return GGPAFFDIDKL;
		}
		if (!AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.AKFBPHIKGDJ.BPFJJNPBMHB)
		{
			return GGPAFFDIDKL;
		}
		if (BPJHFOJPLJN(KCEEFNIBIKJ, out var NEBOBNBAJMD))
		{
			return NEBOBNBAJMD;
		}
		return GGPAFFDIDKL;
	}

	public static bool BPJHFOJPLJN(uint KCEEFNIBIKJ, out string NEBOBNBAJMD)
	{
		NEBOBNBAJMD = string.Empty;
		if (KCEEFNIBIKJ == 0)
		{
			return false;
		}
		JNFMDMPPKID dataById = LKPKEOCIFAI.IIONOHIBMII.GetDataById(KCEEFNIBIKJ);
		if (dataById != null)
		{
			if (Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD == 0)
			{
				NEBOBNBAJMD = dataById.FCMKJABEDAA.EFBNCCHMFCE;
				return true;
			}
			if (Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD == 1)
			{
				NEBOBNBAJMD = dataById.GACIOBIDCLC.EFBNCCHMFCE;
				return true;
			}
		}
		return false;
	}
}
