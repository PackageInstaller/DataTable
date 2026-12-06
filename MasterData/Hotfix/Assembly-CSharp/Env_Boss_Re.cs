using CommonFrameWork;
using TarodevController;
using UnityEngine;

public class Env_Boss_Re : MonoBehaviour
{
	[SerializeField]
	private bool LeftUp_in;

	[SerializeField]
	private bool LeftDown_in;

	[SerializeField]
	private bool RightUp_in;

	[SerializeField]
	private bool RightDown_in;

	[SerializeField]
	private BoxCollider2D box;

	private HocoldPlayerController ADJLDNENEON;

	public GameObject Boss;

	public bool isOn;

	public Bounds bounds;

	private void FAKKDEIPMGI()
	{
		bounds = box.bounds;
		RightDown_in = bounds.Contains(ADJLDNENEON.IACCDMHFGNC);
		LeftUp_in = bounds.Contains(ADJLDNENEON.HFOPFBKKOFI);
		RightUp_in = bounds.Contains(ADJLDNENEON.INEFCDHNNDM);
		LeftDown_in = bounds.Contains(ADJLDNENEON.ENDCAJMJALL);
	}

	public Env_Boss_Re()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void Start()
	{
		box = GetComponent<BoxCollider2D>();
		bounds = box.bounds;
		ADJLDNENEON = MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player;
	}

	private void AEFBLOOHDLJ()
	{
		if ((RightDown_in || LeftDown_in || RightUp_in || LeftUp_in) && !isOn)
		{
			Boss.SetActive(value: true);
			MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player.Boss = Boss;
			MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player.IJOMGJCNKMK(LDIKKALICGJ: false);
			isOn = true;
		}
	}

	private void Update()
	{
		FAKKDEIPMGI();
		AEFBLOOHDLJ();
	}
}
