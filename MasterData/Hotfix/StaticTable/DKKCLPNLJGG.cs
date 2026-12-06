using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

[DefaultMember("Item")]
public class DKKCLPNLJGG : IReadOnlyList<IReadOnlyList<int>>, IEnumerable<IReadOnlyList<int>>, IEnumerable, IReadOnlyCollection<IReadOnlyList<int>>
{
	[CompilerGenerated]
	private static readonly DKKCLPNLJGG BENMPIJMNJI__BackingField = new DKKCLPNLJGG(string.Empty);

	private List<List<int>> INBFCNFBGLG;

	public static DKKCLPNLJGG KCACOICILOO
	{
		[CompilerGenerated]
		get
		{
			return BENMPIJMNJI__BackingField;
		}
	}

	public int PLOJGEPEHHL => INBFCNFBGLG.Count;

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public IReadOnlyList<int> get_Item(int JFDBEBMJNEE)
	{
		return INBFCNFBGLG.get_Item(JFDBEBMJNEE);
	}

	public void PKBKGFGNFBL(List<List<int>> DMLAAAJAFLL)
	{
		INBFCNFBGLG = DMLAAAJAFLL;
	}

	IEnumerator<IReadOnlyList<int>> IEnumerable<IReadOnlyList<int>>.GetEnumerator()
	{
		return INBFCNFBGLG.GetEnumerator();
	}

	public static DKKCLPNLJGG CPHAJOBJLKL(string FJPEDDJOIPP, char[] LEFAJMHGPDB = null, char[] GGLEEOPDPJP = null)
	{
		if (!string.IsNullOrEmpty(FJPEDDJOIPP))
		{
			return new DKKCLPNLJGG(FJPEDDJOIPP, LEFAJMHGPDB, GGLEEOPDPJP);
		}
		return KCACOICILOO;
	}

	public DKKCLPNLJGG(List<List<int>> DMLAAAJAFLL)
	{
		INBFCNFBGLG = DMLAAAJAFLL;
	}

	private DKKCLPNLJGG(string FJPEDDJOIPP, char[] LEFAJMHGPDB = null, char[] GGLEEOPDPJP = null)
	{
		if (string.IsNullOrEmpty(FJPEDDJOIPP))
		{
			INBFCNFBGLG = new List<List<int>>();
			return;
		}
		string[] array = FJPEDDJOIPP.Split(LEFAJMHGPDB ?? FOLNGIKNDAM.BBGAPLBKDPF);
		INBFCNFBGLG = new List<List<int>>(array.Length);
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			string[] array3 = text.Split(GGLEEOPDPJP ?? FOLNGIKNDAM.BMBICLNFCJL);
			if (array3.Length == 0)
			{
				continue;
			}
			List<int> list = global::CBJBMMNFNCJ<List<int>>.BPNNBLKPKGL();
			string[] array4 = array3;
			foreach (string text2 in array4)
			{
				if (int.TryParse(text2, out var result))
				{
					list.Add(result);
				}
				else
				{
					NKPCJIMOOLG.HCACLDKOOCC("Condition解析失败, " + FJPEDDJOIPP + " 中有无法无法正确解析为int的字符:" + text2);
				}
			}
			if (list.Count > 0)
			{
				INBFCNFBGLG.Add(list);
			}
			else
			{
				global::CBJBMMNFNCJ<List<int>>.ReleaseGlobal(list);
			}
		}
	}

	public static DKKCLPNLJGG CPHAJOBJLKL(List<List<int>> DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL != null && DMLAAAJAFLL.Count != 0)
		{
			return new DKKCLPNLJGG(DMLAAAJAFLL);
		}
		return KCACOICILOO;
	}

	public List<List<int>>.Enumerator GGGLCIHLBOA()
	{
		return INBFCNFBGLG.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GGGLCIHLBOA();
	}

	public List<List<int>> GHMPEKMPECH()
	{
		return INBFCNFBGLG;
	}
}
