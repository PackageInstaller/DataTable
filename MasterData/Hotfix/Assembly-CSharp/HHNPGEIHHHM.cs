using System.Collections.Generic;
using System.Text;

public sealed class HHNPGEIHHHM<TValue>
{
	private readonly Dictionary<object, TValue> LCBHMFEIEDN = new Dictionary<object, TValue>();

	private readonly IComparer<TValue> JKLJGOBGLCI;

	public int PLOJGEPEHHL => LCBHMFEIEDN.Count;

	public string DNPADPBJIKE
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			PJGOLEECNFG(stringBuilder);
			return stringBuilder.ToString();
		}
	}

	public void NIJCKENBIHJ()
	{
		LCBHMFEIEDN.Clear();
	}

	public void PJGOLEECNFG(StringBuilder NLPHAFMBOPM)
	{
		NLPHAFMBOPM.Append("requests=").Append(LCBHMFEIEDN.Count);
		foreach (KeyValuePair<object, TValue> item in LCBHMFEIEDN)
		{
			NLPHAFMBOPM.Append(' ').Append(item.Key.GetType().Name).Append('=')
				.Append(item.Value);
		}
	}

	public void KNENHEMPCIB(object AGFOOEIJDHF, TValue IMBDBDFDNLH)
	{
		if (AGFOOEIJDHF != null)
		{
			LCBHMFEIEDN.set_Item(AGFOOEIJDHF, IMBDBDFDNLH);
		}
	}

	public void GCOIBHGFMOC(object AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF != null)
		{
			LCBHMFEIEDN.Remove(AGFOOEIJDHF);
		}
	}

	public HHNPGEIHHHM(IComparer<TValue> JJEBDHHFPMK = null)
	{
		JKLJGOBGLCI = JJEBDHHFPMK ?? Comparer<TValue>.Default;
	}

	public bool AIKMJINHDPL(out TValue DNBDFPBIBFH)
	{
		DNBDFPBIBFH = default;
		bool flag = false;
		foreach (TValue value in LCBHMFEIEDN.Values)
		{
			if (!flag || JKLJGOBGLCI.Compare(value, DNBDFPBIBFH) > 0)
			{
				DNBDFPBIBFH = value;
				flag = true;
			}
		}
		return flag;
	}
}
