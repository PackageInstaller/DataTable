using System.IO;
using CommonFrameWork;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class GEBMINOJKMJ : EFFONEHGDLG
{
	private int PFMIPNCCCPN = -1;

	private void PHLDDMHJJNC(object KLEKEKBHFIK, EGHPGMEADBO FJOHFBDLKDH)
	{
		if (FJOHFBDLKDH.ADKKCCMNPCJ == PFMIPNCCCPN)
		{
			EGBKEAOKEKP();
		}
	}

	private void JEKAPBCHDAD()
	{
		Singleton<MNNJGFGPHPK>.Instance.BIIAAFGOPAA += JMKJMBHAEEE;
		Singleton<MNNJGFGPHPK>.Instance.DNIDCIOMFAL += PHLDDMHJJNC;
	}

	private void EGBKEAOKEKP()
	{
		NJGKICPJIHN = true;
		PHJCPMLFECH();
	}

	protected override void MMIDJPDOJFF()
	{
		string jMOINLNKJOK = FFHMEDHDOCG.OGBCKEJADFL() + "/" + FFHMEDHDOCG.BFDNFOCGAEL("bk_stc_pb_size.json");
		JEKAPBCHDAD();
		PFMIPNCCCPN = Singleton<MNNJGFGPHPK>.Instance.MNANNKNEGLP(jMOINLNKJOK);
	}

	protected override bool CAOJHKDDDIB()
	{
		return ResUtils.HINKOMFKEFD();
	}

	private void PHJCPMLFECH()
	{
		Singleton<MNNJGFGPHPK>.Instance.BIIAAFGOPAA -= JMKJMBHAEEE;
		Singleton<MNNJGFGPHPK>.Instance.DNIDCIOMFAL -= PHLDDMHJJNC;
	}

	private void JMKJMBHAEEE(object KLEKEKBHFIK, CNNEIADNGKN FJOHFBDLKDH)
	{
		if (FJOHFBDLKDH.ADKKCCMNPCJ != PFMIPNCCCPN)
		{
			return;
		}
		using (MemoryStream stream = new MemoryStream(FJOHFBDLKDH.MGPCNEHHGHL))
		{
			using StreamReader streamReader = new StreamReader(stream);
			JObject jObject = (JObject)JsonConvert.DeserializeObject(streamReader.ReadToEnd());
			HKOEOANHMCI = (ulong)jObject.get_Item("size");
		}
		EGBKEAOKEKP();
	}
}
