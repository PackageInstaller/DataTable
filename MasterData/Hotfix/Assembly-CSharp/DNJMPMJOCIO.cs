using System;
using System.Collections.Generic;
using AVG3DSystem;
using LogEngine;
using UnityEngine;

public class DNJMPMJOCIO
{
	public class LPGDOJELIFL
	{
		public string DLKNFFECCEJ = "";

		public float PLMGEHDBGHL;

		public float DICDPMKDPDN;

		public float BIHMLNMMIFD;

		public int HCKICGIGPHG;

		public int EGGEFINGMOK;

		public int EKCEMPEGPLG;

		public float NLEPJEHDPIN = 1f;

		public LPGDOJELIFL(string DLKNFFECCEJ, float PLMGEHDBGHL, float DICDPMKDPDN, float BIHMLNMMIFD, int HCKICGIGPHG, int EGGEFINGMOK, int EKCEMPEGPLG, float NLEPJEHDPIN)
		{
			this.DLKNFFECCEJ = DLKNFFECCEJ;
			this.PLMGEHDBGHL = PLMGEHDBGHL;
			this.DICDPMKDPDN = DICDPMKDPDN;
			this.BIHMLNMMIFD = BIHMLNMMIFD;
			this.HCKICGIGPHG = HCKICGIGPHG;
			this.EGGEFINGMOK = EGGEFINGMOK;
			this.EKCEMPEGPLG = EKCEMPEGPLG;
			this.NLEPJEHDPIN = NLEPJEHDPIN;
		}
	}

	private AVG3DEngine KABEFJGNOMD;

	private List<Action> MAHCIIDIGAB = new List<Action>();

	private Dictionary<Transform, Action> JLKJBJLBFKK = new Dictionary<Transform, Action>();

	private Dictionary<string, GameObject> CNAGADOCAAO = new Dictionary<string, GameObject>();

	public AVG3DEngine AFCNKFAELJK => KABEFJGNOMD;

	public Dictionary<string, GameObject> MPAIHCHFFHO => CNAGADOCAAO;

	public void ALCGNHBGIJI(Transform IEELGIJIDAL, Action CALAGKJPPDG)
	{
		if (IEELGIJIDAL == null)
		{
			LoggerHelper.Info("[AVG3D] AddEndPageTask failed: Target is null !!");
		}
		else
		{
			JLKJBJLBFKK.set_Item(IEELGIJIDAL, CALAGKJPPDG);
		}
	}

	public int JAKEBIAHLDN(Action CALAGKJPPDG)
	{
		MAHCIIDIGAB.Add(CALAGKJPPDG);
		return MAHCIIDIGAB.Count - 1;
	}

	internal void NIJCKENBIHJ()
	{
		MAHCIIDIGAB.Clear();
		JLKJBJLBFKK.Clear();
		CNAGADOCAAO.Clear();
	}

	public GameObject HNOGMECDACG(string DLKNFFECCEJ)
	{
		if (JGEJNDODHIP.FNGCCMMKDEK(DLKNFFECCEJ))
		{
			return null;
		}
		DLKNFFECCEJ = DLKNFFECCEJ.Replace("(Clone)", "");
		if (CNAGADOCAAO.ContainsKey(DLKNFFECCEJ) && CNAGADOCAAO.get_Item(DLKNFFECCEJ) != null)
		{
			return CNAGADOCAAO.get_Item(DLKNFFECCEJ);
		}
		if (AFCNKFAELJK.IBLHFEPPAHI.MetaData == null)
		{
			LoggerHelper.Error("AVG3D AVG3DItemManager.Utils GetTargetItem engine.DataManager.MetaData == null.");
			return null;
		}
		GameObject gameObject = AFCNKFAELJK.IBLHFEPPAHI.MetaData.HNOGMECDACG(DLKNFFECCEJ);
		if (gameObject != null)
		{
			CNAGADOCAAO.set_Item(DLKNFFECCEJ, gameObject);
		}
		return gameObject;
	}

	public void OECNENIDECO(int IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ < 0 || IHCHOJFOAAJ >= MAHCIIDIGAB.Count)
		{
			LoggerHelper.Error($"[AVG3D] RemoveUpdateTask id invalid: {IHCHOJFOAAJ}");
		}
		else
		{
			MAHCIIDIGAB.set_Item(IHCHOJFOAAJ, (Action)null);
		}
	}

	public void LPEGGCCNIFM()
	{
		if (JLKJBJLBFKK.Count != 0)
		{
			List<Action> list = new List<Action>(JLKJBJLBFKK.Values);
			JLKJBJLBFKK.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				list.get_Item(i)?.Invoke();
			}
		}
	}

	public void LKOLLIOIEBI()
	{
		for (int i = 0; i < MAHCIIDIGAB.Count; i++)
		{
			MAHCIIDIGAB.get_Item(i)?.Invoke();
		}
	}

	public static float OMHDELNALCN(float IPIKHBEBLAK, float JCAIHGAEPDD, float ACCGGGPIHAM, float LMPKNNDBFFF)
	{
		if (Mathf.Approximately(JCAIHGAEPDD, 0f))
		{
			return IPIKHBEBLAK;
		}
		if (JCAIHGAEPDD * ACCGGGPIHAM < 0f)
		{
			LMPKNNDBFFF = Mathf.Min((0f - JCAIHGAEPDD) / ACCGGGPIHAM, LMPKNNDBFFF);
		}
		return IPIKHBEBLAK + JCAIHGAEPDD * LMPKNNDBFFF + 0.5f * ACCGGGPIHAM * LMPKNNDBFFF * LMPKNNDBFFF;
	}

	public void ALGGDNHIJGC(LPGDOJELIFL BLBAOLKJKLI)
	{
		string dLKNFFECCEJ = BLBAOLKJKLI.DLKNFFECCEJ;
		GameObject gameObject = HNOGMECDACG(dLKNFFECCEJ);
		if (gameObject == null)
		{
			LoggerHelper.Error("AVG3D AVG3DItemManager targetItem == null. " + dLKNFFECCEJ);
			return;
		}
		gameObject.transform.localPosition = new Vector3(BLBAOLKJKLI.PLMGEHDBGHL, BLBAOLKJKLI.DICDPMKDPDN, BLBAOLKJKLI.BIHMLNMMIFD);
		gameObject.transform.localRotation = Quaternion.Euler(new Vector3(BLBAOLKJKLI.HCKICGIGPHG, BLBAOLKJKLI.EGGEFINGMOK, BLBAOLKJKLI.EKCEMPEGPLG));
		gameObject.transform.localScale = new Vector3(BLBAOLKJKLI.NLEPJEHDPIN, BLBAOLKJKLI.NLEPJEHDPIN, BLBAOLKJKLI.NLEPJEHDPIN);
	}

	public void HICEPLLGGDI(uint MDGKPNMCALN, bool HAMJCPFIONN)
	{
		HICEPLLGGDI(MDGKPNMCALN.ToString(), HAMJCPFIONN);
	}

	public void HICEPLLGGDI(string FDPFLMLGKMJ, bool HAMJCPFIONN)
	{
		GameObject gameObject = HNOGMECDACG(FDPFLMLGKMJ);
		if (gameObject == null)
		{
			LoggerHelper.Error("AVG3D SetCharacterVisible targetItem == null. " + FDPFLMLGKMJ);
		}
		else
		{
			gameObject.KJKHOEOBEPE(HAMJCPFIONN);
		}
	}

	public static Vector3 LOFOLDDJJFB(Vector3 ODIAIHKNNIM, Vector3 JCAIHGAEPDD, Vector3 ACCGGGPIHAM, float LMPKNNDBFFF)
	{
		return new Vector3(OMHDELNALCN(ODIAIHKNNIM.x, JCAIHGAEPDD.x, ACCGGGPIHAM.x, LMPKNNDBFFF), ODIAIHKNNIM.y + JCAIHGAEPDD.y * LMPKNNDBFFF + 0.5f * ACCGGGPIHAM.y * LMPKNNDBFFF * LMPKNNDBFFF, OMHDELNALCN(ODIAIHKNNIM.z, JCAIHGAEPDD.z, ACCGGGPIHAM.z, LMPKNNDBFFF));
	}

	public void PELJOKFIPKN(Transform IEELGIJIDAL)
	{
		if (IEELGIJIDAL == null)
		{
			LoggerHelper.Info("[AVG3D] RemoveEndPageTask failed: Target is null !!");
		}
		else
		{
			JLKJBJLBFKK.Remove(IEELGIJIDAL);
		}
	}

	public DNJMPMJOCIO(AVG3DEngine KABEFJGNOMD)
	{
		this.KABEFJGNOMD = KABEFJGNOMD;
	}
}
