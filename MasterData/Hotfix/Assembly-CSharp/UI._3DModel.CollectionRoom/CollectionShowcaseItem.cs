using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

namespace UI._3DModel.CollectionRoom;

public class CollectionShowcaseItem : MonoBehaviour
{
	private float IMBKDMMHKIN = 100f;

	private float PIEIENJHNMP = 0.0001f;

	[SerializeField]
	private Vector3 _posA;

	[SerializeField]
	private Vector3 _posB;

	[SerializeField]
	private Vector2Int maxLength;

	[SerializeField]
	private Vector3 _startPos;

	private uint[][] OHELFPBLEBB;

	private RaycastHit[] BLPLCHDGCKA = new RaycastHit[1];

	private List<UIHandmadeBoxItem> GMJELIAALBP;

	private GameObject BPDFDFGPHCP;

	public Vector2Int MOHAJCKEMHL => maxLength;

	public uint[][] PJPCOFLMBJJ
	{
		get
		{
			if (OHELFPBLEBB != null)
			{
				return OHELFPBLEBB;
			}
			OHELFPBLEBB = new uint[maxLength.x][];
			for (int i = 0; i < maxLength.x; i++)
			{
				OHELFPBLEBB[i] = new uint[maxLength.y];
			}
			return OHELFPBLEBB;
		}
	}

	private Camera KPADMDOFCMJ
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}
	}

	private Camera EACOILHKGIO
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}
	}

	public bool HLALIONNOKO(uint FDFDMHAIGAM, Vector2Int AIGIHCNDCGL)
	{
		long num = FDFDMHAIGAM + AIGIHCNDCGL.x;
		if (num > maxLength.x)
		{
			return false;
		}
		int y = AIGIHCNDCGL.y;
		if (y > maxLength.y)
		{
			return false;
		}
		for (uint num2 = FDFDMHAIGAM; num2 < num; num2++)
		{
			for (int i = 0; i < y; i++)
			{
				if (PJPCOFLMBJJ[num2][i] == 1)
				{
					return false;
				}
			}
		}
		return true;
	}

	public void DAICJNFOHJJ()
	{
		if (GMJELIAALBP == null || GMJELIAALBP.Count <= 0)
		{
			return;
		}
		foreach (UIHandmadeBoxItem item in GMJELIAALBP)
		{
			item.PLDEKPHBOJM();
		}
	}

	public bool JKODDMHHPFC(uint FDFDMHAIGAM, Vector2Int AIGIHCNDCGL)
	{
		if (FDFDMHAIGAM > maxLength.x - 1)
		{
			return false;
		}
		if (FDFDMHAIGAM + AIGIHCNDCGL.x > maxLength.x)
		{
			return false;
		}
		if (AIGIHCNDCGL.y > maxLength.y)
		{
			return false;
		}
		return true;
	}

	public void GDJBEFJPIHP()
	{
	}

	public void OHKLCLIKKCD(uint FDFDMHAIGAM, bool PENPOOIIFLP, GameObject BPHHALPPCME)
	{
		Vector3 vector = PLBDIDJACPG(FDFDMHAIGAM);
		Vector3 position = vector;
		if (PENPOOIIFLP)
		{
			float num = BPHHALPPCME.GetComponent<BoxCollider>().size.x * BPHHALPPCME.transform.localScale.x;
			position = vector + num / 2f * transform.right;
		}
		BPHHALPPCME.transform.position = position;
	}

	public void DPFICIBAILK(uint FDFDMHAIGAM, Vector2Int AIGIHCNDCGL, bool LDBDNHNOCFN = true)
	{
		if (!HLALIONNOKO(FDFDMHAIGAM, AIGIHCNDCGL) & LDBDNHNOCFN)
		{
			return;
		}
		long num = FDFDMHAIGAM + AIGIHCNDCGL.x;
		if (num > maxLength.x)
		{
			return;
		}
		int y = AIGIHCNDCGL.y;
		if (y > maxLength.y)
		{
			return;
		}
		for (uint num2 = FDFDMHAIGAM; num2 < num; num2++)
		{
			for (int i = 0; i < y; i++)
			{
				if (LDBDNHNOCFN)
				{
					PJPCOFLMBJJ[num2][i] = 1u;
				}
				else
				{
					PJPCOFLMBJJ[num2][i] = 0u;
				}
			}
		}
		if (GMJELIAALBP == null || GMJELIAALBP.Count == 0 || AIGIHCNDCGL == default(Vector2Int))
		{
			return;
		}
		foreach (UIHandmadeBoxItem item in GMJELIAALBP)
		{
			Vector2Int bKBOJCBNHBA = new Vector2Int((int)FDFDMHAIGAM, 0);
			item.DPFICIBAILK(bKBOJCBNHBA, AIGIHCNDCGL, LDBDNHNOCFN);
		}
	}

	public Vector3 PLBDIDJACPG(uint FDFDMHAIGAM)
	{
		if (FDFDMHAIGAM > MOHAJCKEMHL.x - 1)
		{
			return default;
		}
		Vector3 position = _startPos + (float)FDFDMHAIGAM * 0.2f * Vector3.right;
		return transform.TransformPoint(position);
	}

	private float KECBJCENGDK(Vector3 CONEILLICCH, Vector3 MAFGBGEHLBJ)
	{
		if (Physics.defaultPhysicsScene.Raycast(CONEILLICCH, MAFGBGEHLBJ, out var hitInfo, IMBKDMMHKIN))
		{
			return hitInfo.distance;
		}
		return 0f;
	}

	public void OBNMLIAKNNN()
	{
		for (int i = 1; i < 2; i++)
		{
			PJPCOFLMBJJ[i][0] = 1u;
		}
	}

	public void BAIAOLBGAEM()
	{
		if (GMJELIAALBP == null || GMJELIAALBP.Count == 0)
		{
			return;
		}
		foreach (UIHandmadeBoxItem item in GMJELIAALBP)
		{
			Vector3 position = BPPLDPAIAMN(item.ILPJBHMHCGP);
			item.transform.position = position;
		}
	}

	public void MNFLEJHONOC(UIHandmadeBoxItem.IONEANFAMNL HOEPENOLMLG)
	{
		foreach (UIHandmadeBoxItem item in GMJELIAALBP)
		{
			item.APHONHMEMJG(HOEPENOLMLG);
		}
	}

	public void BCEIJIAHMOJ(int JFDBEBMJNEE)
	{
		GMJELIAALBP = new List<UIHandmadeBoxItem>();
		if (transform.childCount > 0)
		{
			for (int i = 0; i < transform.childCount; i++)
			{
				Object.Destroy(transform.GetChild(i).gameObject);
			}
		}
		BPDFDFGPHCP = new GameObject("HandmadeBoxItemRoot");
		BPDFDFGPHCP.transform.SetParent(transform, worldPositionStays: false);
		for (int j = 0; j < maxLength.x; j++)
		{
			for (int k = 0; k < maxLength.y; k++)
			{
				KNPHFDLELDO(j, k);
			}
		}
	}

	public void GIFJGICHACF()
	{
		if (GMJELIAALBP == null || GMJELIAALBP.Count <= 0)
		{
			return;
		}
		foreach (UIHandmadeBoxItem item in GMJELIAALBP)
		{
			item.APHONHMEMJG(UIHandmadeBoxItem.IONEANFAMNL.Normal);
		}
	}

	public void MMIMGCLMMMG(bool HAGLNLAFGNA)
	{
		BPDFDFGPHCP.KJKHOEOBEPE(HAGLNLAFGNA);
		if (HAGLNLAFGNA)
		{
			DAICJNFOHJJ();
		}
	}

	private void KNPHFDLELDO(int MGNGEPIFCGB, int EIMFOCJDJHP)
	{
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JIHBCHBANFI("HandmadeBoxItem");
		Transform transform = gameObject.transform;
		transform.name = $"HandmadeBoxItem_{MGNGEPIFCGB}_{EIMFOCJDJHP}";
		UIHandmadeBoxItem component = gameObject.GetComponent<UIHandmadeBoxItem>();
		transform.transform.SetParent(BPDFDFGPHCP.transform, worldPositionStays: false);
		component.LPGHBBNLIFA();
		component.PFCMEJCNCJO(MGNGEPIFCGB, EIMFOCJDJHP);
		GMJELIAALBP.Add(component);
	}

	private void KJPMEEPLKHH(Vector3 MICLJJNHJEA, Vector3 OEKBDIEELED)
	{
		Vector3 right = Vector3.right;
		Vector3 up = Vector3.up;
		Vector3 vector = MICLJJNHJEA.x / 2f * right + MICLJJNHJEA.y / 2f * up;
		_posA = OEKBDIEELED - vector;
		_posB = OEKBDIEELED + vector;
		_startPos = _posA;
		maxLength = default;
		maxLength.x = Mathf.FloorToInt(MICLJJNHJEA.x / 0.2f + PIEIENJHNMP);
		maxLength.y = Mathf.FloorToInt(MICLJJNHJEA.y / 0.2f + PIEIENJHNMP);
	}

	private Vector3 BPPLDPAIAMN(Vector2Int FDFDMHAIGAM)
	{
		if (FDFDMHAIGAM.x > MOHAJCKEMHL.x - 1)
		{
			return default;
		}
		if (FDFDMHAIGAM.y > MOHAJCKEMHL.y - 1)
		{
			return default;
		}
		Vector3 position = _startPos + ((float)FDFDMHAIGAM.x + 0.5f) * 0.2f * Vector3.right + ((float)FDFDMHAIGAM.y + 0.5f) * 0.2f * Vector3.up + 0.2f * Vector3.back;
		return transform.TransformPoint(position);
	}

	public Vector2Int OLLKOCBJJAE(Vector3 GPAMMKPMLML)
	{
		if (!Physics.Raycast(KPADMDOFCMJ.ScreenPointToRay(GPAMMKPMLML), out var hitInfo, 100f, 1 << KBEBLHEANKM.CLHJIHFHPBO()))
		{
			return new Vector2Int(255, 255);
		}
		RaycastHit raycastHit = hitInfo;
		Vector3 vector = transform.InverseTransformPoint(raycastHit.point);
		return new Vector2Int((int)((vector.x - _posA.x) / 0.2f), (int)((vector.y - _posA.y) / 0.2f));
	}

	public bool PFGAHOBANKC(Vector3 GPAMMKPMLML)
	{
		if (!Physics.Raycast(KPADMDOFCMJ.ScreenPointToRay(GPAMMKPMLML), out var hitInfo, 100f, 1 << KBEBLHEANKM.CLHJIHFHPBO()))
		{
			return false;
		}
		RaycastHit raycastHit = hitInfo;
		Vector3 point = raycastHit.point;
		Vector3 vector = transform.InverseTransformPoint(point);
		if (vector.x > _posA.x && vector.x < _posB.x && vector.y > _posA.y)
		{
			return vector.y < _posB.y;
		}
		return false;
	}

	public void BOHGDDNHAAG(Vector2Int BKBOJCBNHBA, Vector2Int AJKFCPJPDHH)
	{
		bool flag = HLALIONNOKO((uint)BKBOJCBNHBA.x, AJKFCPJPDHH);
		foreach (UIHandmadeBoxItem item in GMJELIAALBP)
		{
			item.NKBLDOJBBNC(!flag);
			item.BOHGDDNHAAG(BKBOJCBNHBA, AJKFCPJPDHH);
		}
	}

	public void AGPNFLOEJOG()
	{
		OHELFPBLEBB = new uint[11][];
	}

	public void DPOGDPGHIFO(Vector2Int FDFDMHAIGAM, bool PENPOOIIFLP, GameObject BPHHALPPCME)
	{
		Vector3 vector = BPPLDPAIAMN(FDFDMHAIGAM);
		Vector3 position = vector;
		if (PENPOOIIFLP)
		{
			BoxCollider component = BPHHALPPCME.GetComponent<BoxCollider>();
			float num = component.size.x * BPHHALPPCME.transform.localScale.x;
			float num2 = component.size.y * BPHHALPPCME.transform.localScale.y;
			position = vector + num / 2f * transform.right + num2 / 2f * transform.up;
		}
		BPHHALPPCME.transform.position = position;
	}

	public void MHEEICBDOEE()
	{
		if (GMJELIAALBP == null)
		{
			return;
		}
		foreach (UIHandmadeBoxItem item in GMJELIAALBP)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.gameObject);
		}
		GMJELIAALBP.Clear();
	}

	public void ILOHGFOJIGK(Vector2Int FDFDMHAIGAM, bool PENPOOIIFLP, RectTransform BPHHALPPCME)
	{
		Vector3 mJKKFAGFKPA = BPPLDPAIAMN(FDFDMHAIGAM);
		RectTransform component = BPHHALPPCME.transform.parent.GetComponent<RectTransform>();
		HNPDKPBBNJF.IHNJBBGADJC(Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, mJKKFAGFKPA, component, BPHHALPPCME, Camera.main);
	}
}
