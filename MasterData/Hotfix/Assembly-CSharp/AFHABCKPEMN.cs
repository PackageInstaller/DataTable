using System;
using System.Collections.Generic;

public class AFHABCKPEMN
{
	public interface PGCAIIDPAED
	{
		T NEDAHPKNLFL<T>() where T : class;

		void PAALJGMPJPF<T>(T HKBBKOHEFBM) where T : BCAKHCALEFL;
	}

	private Dictionary<Type, PGCAIIDPAED> KOGNCAJCFBK;

	public AFHABCKPEMN()
	{
		KOGNCAJCFBK = new Dictionary<Type, PGCAIIDPAED>();
	}

	private void BABKHNIDEKA()
	{
	}

	private void BABKHNIDEKA<T>(T MEOJCIHJJNN) where T : BCAKHCALEFL
	{
		MEOJCIHJJNN.HBLIAAAFPEH();
	}

	private PGCAIIDPAED EKIFDOHFGPC<T>() where T : BCAKHCALEFL
	{
		Type typeFromHandle = typeof(T);
		if (!KOGNCAJCFBK.TryGetValue(typeFromHandle, out var value))
		{
			value = new global::DLMGAOALFBC<T>(BABKHNIDEKA, null);
			KOGNCAJCFBK.Add(typeFromHandle, value);
		}
		return value;
	}

	public T CPHAJOBJLKL<T>() where T : BCAKHCALEFL, new()
	{
		return EKIFDOHFGPC<T>().NEDAHPKNLFL<T>();
	}

	public void BGEOHDGJPOC()
	{
		KOGNCAJCFBK?.Clear();
	}

	public void GCOIBHGFMOC<T>(T FEEFMPNHIOM) where T : BCAKHCALEFL
	{
		Type type = FEEFMPNHIOM.GetType();
		if (KOGNCAJCFBK.TryGetValue(type, out var value))
		{
			value.PAALJGMPJPF(FEEFMPNHIOM);
		}
	}
}
