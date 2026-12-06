using System.Collections;
using System.Collections.Generic;
using System.Reflection;

[DefaultMember("Item")]
public class ICMPPGFPHGI<T> : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>
{
	private List<T> FEGEDDDLOBM;

	public int PLOJGEPEHHL => FEGEDDDLOBM.Count;

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public T get_Item(int JFDBEBMJNEE)
	{
		return FEGEDDDLOBM.get_Item(JFDBEBMJNEE);
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return FEGEDDDLOBM.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GGGLCIHLBOA();
	}

	public ICMPPGFPHGI(IList<T> IMJEPJKHLDA)
	{
		FEGEDDDLOBM = new List<T>(IMJEPJKHLDA.Count);
		for (int i = 0; i < IMJEPJKHLDA.Count; i++)
		{
			FEGEDDDLOBM.Add(IMJEPJKHLDA.get_Item(i));
		}
	}

	public List<T>.Enumerator GGGLCIHLBOA()
	{
		return FEGEDDDLOBM.GetEnumerator();
	}
}
