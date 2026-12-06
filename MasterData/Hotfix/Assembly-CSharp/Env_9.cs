using CommonFrameWork;
using TarodevController;
using UnityEngine;

public class Env_9 : MonoBehaviour
{
	private float FCIOKGBONON;

	private HocoldPlayerController ADJLDNENEON;

	public float Time_1;

	public float Time_2;

	public Color color_on;

	public Color color_off;

	private Vector3 HIBJHKBGELE;

	private Bounds DFADCJIPDON;

	[SerializeField]
	private SpriteRenderer sr;

	[SerializeField]
	private BoxCollider2D box;

	public BoxCollider2D testBox;

	[SerializeField]
	private bool LeftUp_in;

	[SerializeField]
	private bool LeftDown_in;

	[SerializeField]
	private bool RightUp_in;

	[SerializeField]
	private bool RightDown_in;

	private void Start()
	{
		sr = GetComponent<SpriteRenderer>();
		box = GetComponent<BoxCollider2D>();
		sr.color = color_on;
		DFADCJIPDON = testBox.bounds;
		ADJLDNENEON = MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player;
	}

	public Env_9()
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

	private void FAKKDEIPMGI()
	{
		DFADCJIPDON = testBox.bounds;
		RightDown_in = DFADCJIPDON.Contains(ADJLDNENEON.IACCDMHFGNC);
		LeftUp_in = DFADCJIPDON.Contains(ADJLDNENEON.HFOPFBKKOFI);
		RightUp_in = DFADCJIPDON.Contains(ADJLDNENEON.INEFCDHNNDM);
		LeftDown_in = DFADCJIPDON.Contains(ADJLDNENEON.ENDCAJMJALL);
	}

	private void Update()
	{
		FAKKDEIPMGI();
		AEFBLOOHDLJ();
	}

	private void AEFBLOOHDLJ()
	{
		FCIOKGBONON += Time.deltaTime;
		if (FCIOKGBONON > Time_1 && FCIOKGBONON < Time_1 + Time_2)
		{
			box.enabled = false;
			sr.color = color_off;
		}
		if (FCIOKGBONON > Time_1 + Time_2)
		{
			if (!RightDown_in && !LeftUp_in && !RightUp_in && !LeftDown_in)
			{
				box.enabled = true;
				sr.color = color_on;
			}
			FCIOKGBONON = 0f;
		}
	}
}
