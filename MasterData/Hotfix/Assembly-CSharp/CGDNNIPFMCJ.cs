using System;
using System.Collections.Generic;

public class CGDNNIPFMCJ
{
	public interface BEHNAHJDJIH
	{
		T NEDAHPKNLFL<T>(GPHNGNDLJBD MBGNAOPMGKG) where T : class;

		void PAALJGMPJPF<T>(T FEEFMPNHIOM) where T : ACBGLJFICDH;
	}

	private Dictionary<Type, BEHNAHJDJIH> KOGNCAJCFBK;

	private BEHNAHJDJIH EKIFDOHFGPC<T>() where T : ACBGLJFICDH
	{
		Type typeFromHandle = typeof(T);
		if (!KOGNCAJCFBK.TryGetValue(typeFromHandle, out var value))
		{
			value = new global::OHHPIIJNKAH<T>(BABKHNIDEKA, null);
			KOGNCAJCFBK.Add(typeFromHandle, value);
		}
		return value;
	}

	private void BABKHNIDEKA<T>(T IPGDKGJKDNO, GPHNGNDLJBD MBGNAOPMGKG) where T : ACBGLJFICDH
	{
		IPGDKGJKDNO.GGMBBFPLMHH(MBGNAOPMGKG);
	}

	public void BGEOHDGJPOC()
	{
		KOGNCAJCFBK?.Clear();
	}

	public T CPHAJOBJLKL<T>(GPHNGNDLJBD MBGNAOPMGKG) where T : ACBGLJFICDH, new()
	{
		return EKIFDOHFGPC<T>().NEDAHPKNLFL<T>(MBGNAOPMGKG);
	}

	public CGDNNIPFMCJ()
	{
		KOGNCAJCFBK = new Dictionary<Type, BEHNAHJDJIH>();
	}

	public void GCOIBHGFMOC<T>(T FEEFMPNHIOM) where T : ACBGLJFICDH
	{
		Type type = FEEFMPNHIOM.GetType();
		if (KOGNCAJCFBK.TryGetValue(type, out var value))
		{
			value.PAALJGMPJPF(FEEFMPNHIOM);
		}
	}
}
