using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;

public class NKLJOPLJCAC
{
	private Dictionary<int, int> AIPINGOPLJI = new Dictionary<int, int>();

	private List<(int, int)> DMJIFNIPIKO = new List<(int, int)>();

	private Dictionary<int, int> EFBDLPEPLAK = new Dictionary<int, int>();

	private global::KHPBEEOGPIG<int> KOGGAMLDCFB = new global::KHPBEEOGPIG<int>();

	private void BLHHJFMIOFL(int DCNCKLOKFJM)
	{
		KOGGAMLDCFB.HEFNMPNECFI(DCNCKLOKFJM);
		switch (DCNCKLOKFJM)
		{
		case 0:
			Singleton<MessageSystemEx>.Instance.SendMessage(1000012u, KOGGAMLDCFB);
			break;
		case 2:
			Singleton<MessageSystemEx>.Instance.SendMessage(1000012u, KOGGAMLDCFB);
			break;
		case 1:
		case 3:
			Singleton<MessageSystemEx>.Instance.SendMessage(1000012u, KOGGAMLDCFB);
			break;
		}
	}

	public void AIBANLGPMHI()
	{
		foreach (var item in DMJIFNIPIKO)
		{
			switch (item.Item1)
			{
			case 0:
				BLHHJFMIOFL(item.Item2);
				break;
			case 1:
				IINIAACMLPL(item.Item2);
				break;
			case 2:
				CLGDCHHHKML(item.Item2);
				break;
			case 3:
				DJNNDJJFADE(item.Item2);
				break;
			case 5:
				HCONHJDDHPK(item.Item2);
				break;
			}
		}
		if (EFBDLPEPLAK.Count > 0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000090u, EFBDLPEPLAK);
		}
	}

	public void AHFDAIKGOHE(JIEEAGHKNAG EIKBPCDDPBM)
	{
		foreach (KeyValuePair<int, int> item in EIKBPCDDPBM.MDAHDHKODKB())
		{
			bool flag = false;
			int key = item.Key;
			int value = item.Value;
			if (AIPINGOPLJI.TryGetValue(key, out var value2))
			{
				if (value2 != value)
				{
					AIPINGOPLJI.set_Item(key, value);
					flag = true;
				}
			}
			else
			{
				AIPINGOPLJI.Add(key, value);
				flag = true;
			}
			if (flag)
			{
				DMJIFNIPIKO.Add((key, value));
				EFBDLPEPLAK.Add(key, value);
			}
		}
	}

	public void LHMAEEGHHHI()
	{
		DMJIFNIPIKO.Clear();
		EFBDLPEPLAK.Clear();
	}

	private void HCONHJDDHPK(int DCNCKLOKFJM)
	{
		KOGGAMLDCFB.HEFNMPNECFI(DCNCKLOKFJM);
		if (DCNCKLOKFJM == 0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000018u, null);
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000017u, null);
		}
	}

	private void CLGDCHHHKML(int DCNCKLOKFJM)
	{
		KOGGAMLDCFB.HEFNMPNECFI(DCNCKLOKFJM);
		switch (DCNCKLOKFJM)
		{
		case 1:
			Singleton<MessageSystemEx>.Instance.SendMessage(1000032u, KOGGAMLDCFB);
			break;
		case 0:
			Singleton<MessageSystemEx>.Instance.SendMessage(1000032u, KOGGAMLDCFB);
			break;
		case 2:
			Singleton<MessageSystemEx>.Instance.SendMessage(1000032u, KOGGAMLDCFB);
			break;
		case 3:
			break;
		}
	}

	private void IINIAACMLPL(int DCNCKLOKFJM)
	{
		KOGGAMLDCFB.HEFNMPNECFI(DCNCKLOKFJM);
		if (DCNCKLOKFJM == 0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000085u, null);
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000086u, null);
		}
	}

	internal void LILFPKDIDEO()
	{
		AIPINGOPLJI.Clear();
	}

	private void DJNNDJJFADE(int DCNCKLOKFJM)
	{
		KOGGAMLDCFB.HEFNMPNECFI(DCNCKLOKFJM);
		switch (DCNCKLOKFJM)
		{
		case 1:
			Singleton<MessageSystemEx>.Instance.SendMessage(1000015u, null);
			break;
		case 2:
			Singleton<MessageSystemEx>.Instance.SendMessage(1000015u, null);
			break;
		case 3:
			Singleton<MessageSystemEx>.Instance.SendMessage(1000015u, KOGGAMLDCFB);
			break;
		case 0:
			break;
		}
	}

	public bool CGPOKAFGDAF(int PAPJDGEPNMB)
	{
		if (AIPINGOPLJI.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return value != 1;
		}
		return false;
	}
}
