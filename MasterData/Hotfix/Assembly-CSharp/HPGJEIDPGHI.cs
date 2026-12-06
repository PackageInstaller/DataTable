using UnityEngine;

public abstract class HPGJEIDPGHI<T> : MCKDKOLAOEB.ANINKHPPHEN where T : MonoBehaviour
{
	private DMMADHLIJON JCEMKMJHNCN;

	public override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		JCEMKMJHNCN = new DMMADHLIJON();
	}

	public override void CGECMKLPJAO()
	{
		JCEMKMJHNCN.KMLHPPAKNHP<T>(GEFOHDNPMNG.NDCGOBKMNOM());
	}

	public HPGJEIDPGHI(MCKDKOLAOEB NAKDHOEPBKA)
		: base(NAKDHOEPBKA)
	{
	}

	public override void LJBAPOOLLCD()
	{
		if (JCEMKMJHNCN.JOMCFOGAKJM != null)
		{
			JCEMKMJHNCN.JOMCFOGAKJM.BEGKLNCAFOL();
		}
		else
		{
			GUILayout.Label(IBBCCIFKNNG("No Debugger GUI!"));
		}
	}
}
