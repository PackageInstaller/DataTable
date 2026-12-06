using System;
using System.Collections.Generic;

public class CIOJINGFKPP
{
	public interface BHILGAOGCLO
	{
		T NEDAHPKNLFL<T>() where T : class;

		void PAALJGMPJPF<T>(T FEEFMPNHIOM) where T : CJPBKHCEOHB;
	}

	private Dictionary<Type, BHILGAOGCLO> KOGNCAJCFBK;

	private BHILGAOGCLO EKIFDOHFGPC<T>() where T : CJPBKHCEOHB
	{
		Type typeFromHandle = typeof(T);
		if (!KOGNCAJCFBK.TryGetValue(typeFromHandle, out var value))
		{
			value = new global::KKFDPMGGGEB<T>(BABKHNIDEKA, null);
			KOGNCAJCFBK.Add(typeFromHandle, value);
		}
		return value;
	}

	public void GCOIBHGFMOC<T>(T FEEFMPNHIOM) where T : CJPBKHCEOHB
	{
		Type type = FEEFMPNHIOM.GetType();
		if (KOGNCAJCFBK.TryGetValue(type, out var value))
		{
			value.PAALJGMPJPF(FEEFMPNHIOM);
		}
	}

	private void BABKHNIDEKA<T>(T MEOJCIHJJNN) where T : CJPBKHCEOHB
	{
		MEOJCIHJJNN.HBLIAAAFPEH();
		MEOJCIHJJNN.OJFDDFODFIJ();
	}

	public CIOJINGFKPP()
	{
		KOGNCAJCFBK = new Dictionary<Type, BHILGAOGCLO>();
	}

	public void BGEOHDGJPOC()
	{
		KOGNCAJCFBK?.Clear();
	}

	public T CPHAJOBJLKL<T>() where T : CJPBKHCEOHB, new()
	{
		return EKIFDOHFGPC<T>().NEDAHPKNLFL<T>();
	}
}
