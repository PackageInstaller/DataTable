using System.Collections.Generic;
using AVG3D.Common;
using AVG3DSystem;
using LogEngine;
using UnityEngine;

public class ALJGKGCBOGD : MHBKGGJEDMD
{
	private AVG3DCommand_MoodBubble DHHAABAOCFB;

	private string KEPFOCNKMLC = "";

	private uint GLMHFKJLMDP;

	private string OBPFFNOFNIO = "";

	private ELMLEICCMEL MCAAPEKMOIM;

	private bool ABIFNFEAIOP;

	private float ENIGBEEAPEK;

	private AJKNCHEJGEA EKHDOEAKDJN;

	private float AIJEGINEDJP;

	private float FFEENLBCEIF;

	private float BIGCEEPFFOO;

	private Dictionary<ELMLEICCMEL, Vector3> DHPIAPAJEOK = new Dictionary<ELMLEICCMEL, Vector3>
	{
		{
			ELMLEICCMEL.None,
			new Vector3(0f, 0f, 0f)
		},
		{
			ELMLEICCMEL.Left,
			new Vector3(0.15f, 0.1f, 0.1f)
		},
		{
			ELMLEICCMEL.Center,
			new Vector3(0f, 0.15f, 0.2f)
		},
		{
			ELMLEICCMEL.Right,
			new Vector3(-0.15f, 0.1f, 0.1f)
		}
	};

	private GameObject JFCEAEDNPOP;

	public string MHCLLDKNEPE = "Se";

	public string KHJFIAMJMKI;

	public float DOEOEHEPAMB = 1f;

	public ALJGKGCBOGD(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			DHHAABAOCFB = KILDIENPFIK as AVG3DCommand_MoodBubble;
			OBPFFNOFNIO = DHHAABAOCFB.moodBubbleName;
			KEPFOCNKMLC = DHHAABAOCFB.characterName;
			GLMHFKJLMDP = DHHAABAOCFB.gunId;
			MCAAPEKMOIM = DHHAABAOCFB.bubblePosition;
			ABIFNFEAIOP = DHHAABAOCFB.isLoop;
			ENIGBEEAPEK = DHHAABAOCFB.destroyDelaySeconds;
			AIJEGINEDJP = DHHAABAOCFB.offsetX;
			FFEENLBCEIF = DHHAABAOCFB.offsetY;
			BIGCEEPFFOO = DHHAABAOCFB.offsetZ;
		}
	}

	public override bool KOKDAPHLDLA(AVG3DEngine KABEFJGNOMD)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0004: Stack underflow*/^ 5;
		/*Error near IL_0004: Not a type handle*/;
	}

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		if (KABEFJGNOMD.IBLHFEPPAHI.MetaData == null)
		{
			LoggerHelper.Error("[AVG3D] AVG3DCommandMoodBubble engine.DataManager.MetaData == null.");
			return;
		}
		CHENHOFFCIJ(KABEFJGNOMD);
		CMLLDAEDHAL(KABEFJGNOMD);
	}

	private void CHENHOFFCIJ(AVG3DEngine KABEFJGNOMD)
	{
		GameObject gameObject = KABEFJGNOMD.IBLHFEPPAHI.MetaData.JIPOHBMMHEL(KEPFOCNKMLC);
		if (gameObject != null)
		{
			Vector3 aBBKJDBCNFK = DHPIAPAJEOK.get_Item(MCAAPEKMOIM);
			if (MCAAPEKMOIM == ELMLEICCMEL.None)
			{
				aBBKJDBCNFK = new Vector3(AIJEGINEDJP, FFEENLBCEIF, BIGCEEPFFOO);
			}
			FAIPENMBKLM.NCGCNHIMNOA bLBAOLKJKLI = new FAIPENMBKLM.NCGCNHIMNOA(gameObject, KEPFOCNKMLC, GLMHFKJLMDP, OBPFFNOFNIO, ABIFNFEAIOP, ENIGBEEAPEK, aBBKJDBCNFK);
			KABEFJGNOMD.BAECKMHJHKB.KPNDAJHJCOC.DJGDOMNGJAH(bLBAOLKJKLI);
		}
	}

	private void CMLLDAEDHAL(AVG3DEngine KABEFJGNOMD)
	{
	}
}
