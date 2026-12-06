using UnityEngine;

public class HexGridConfigBase : MonoBehaviour
{
	protected EBEAAADCCFJ JCMPGFFGENB = new EBEAAADCCFJ(0, 0);

	protected Material GBAOIEBEDEF;

	protected Material GOKGMDKBIGJ;

	[JDIMOFDFJIA]
	public int GridX;

	[JDIMOFDFJIA]
	public int GridY;

	[JDIMOFDFJIA]
	public int GridId;

	public bool isOn;

	public virtual void HEJDOGFIPMM()
	{
		if (isOn)
		{
			transform.gameObject.GetComponentInChildren<MeshRenderer>().material = GOKGMDKBIGJ;
		}
		else
		{
			transform.gameObject.GetComponentInChildren<MeshRenderer>().material = GBAOIEBEDEF;
		}
	}

	public virtual void MEOEEPEPLCJ(int NOLHMGEFDHO, int MDLJCPCEJCM, int JNMGEKPDOCF, Material GBAOIEBEDEF, Material GOKGMDKBIGJ)
	{
		JCMPGFFGENB = new Vector2Int(MDLJCPCEJCM, JNMGEKPDOCF).BIIGHINOCEH();
		GridX = MDLJCPCEJCM;
		GridY = JNMGEKPDOCF;
		this.GBAOIEBEDEF = GBAOIEBEDEF;
		this.GOKGMDKBIGJ = GOKGMDKBIGJ;
		GridId = AJJMEDJBODO.LGKJJHPPLJM(MDLJCPCEJCM, JNMGEKPDOCF, NOLHMGEFDHO);
	}
}
