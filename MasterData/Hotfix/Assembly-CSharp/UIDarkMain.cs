using System.Collections.Generic;
using UnityEngine;

public class UIDarkMain : MonoBehaviour
{
	public Transform cam;

	private Animator MAMBHNAGHMB;

	public Transform v1;

	public int a;

	public Transform v2;

	public List<BoxCollider> colliderLost = new List<BoxCollider>();

	private float LMPKNNDBFFF;

	private bool LIGNEHLDCCF = true;

	private List<Vector3> DEMFFOODFDF = new List<Vector3>();

	private List<Vector3> FMHKLLEBIIL = new List<Vector3>();

	private List<int> JPFCMHEDDEJ = new List<int>();

	private List<int> DFFHABFCHEP = new List<int>();

	private void OnDrawGizmos()
	{
	}

	private void Awake()
	{
	}

	public void KLBIMIFBBAK()
	{
		DEMFFOODFDF.Clear();
		FMHKLLEBIIL.Clear();
		BoxCollider component = base.transform.GetComponent<BoxCollider>();
		Transform transform = base.transform;
		Vector3 item = transform.transform.TransformPoint(new Vector3(component.center.x - component.size.x / 2f, component.center.y + component.size.y / 2f, component.center.z + component.size.z / 2f));
		Vector3 item2 = transform.transform.TransformPoint(new Vector3(component.center.x + component.size.x / 2f, component.center.y + component.size.y / 2f, component.center.z + component.size.z / 2f));
		Vector3 item3 = transform.transform.TransformPoint(new Vector3(component.center.x - component.size.x / 2f, component.center.y + component.size.y / 2f, component.center.z - component.size.z / 2f));
		Vector3 item4 = transform.transform.TransformPoint(new Vector3(component.center.x + component.size.x / 2f, component.center.y + component.size.y / 2f, component.center.z - component.size.z / 2f));
		DEMFFOODFDF.Add(item);
		DEMFFOODFDF.Add(item2);
		DEMFFOODFDF.Add(item4);
		DEMFFOODFDF.Add(item3);
		Vector3 item5 = transform.transform.TransformPoint(new Vector3(component.center.x - component.size.x / 2f, component.center.y - component.size.y / 2f, component.center.z + component.size.z / 2f));
		Vector3 item6 = transform.transform.TransformPoint(new Vector3(component.center.x + component.size.x / 2f, component.center.y - component.size.y / 2f, component.center.z + component.size.z / 2f));
		Vector3 item7 = transform.transform.TransformPoint(new Vector3(component.center.x - component.size.x / 2f, component.center.y - component.size.y / 2f, component.center.z - component.size.z / 2f));
		Vector3 item8 = transform.transform.TransformPoint(new Vector3(component.center.x + component.size.x / 2f, component.center.y - component.size.y / 2f, component.center.z - component.size.z / 2f));
		FMHKLLEBIIL.Add(item5);
		FMHKLLEBIIL.Add(item6);
		FMHKLLEBIIL.Add(item8);
		FMHKLLEBIIL.Add(item7);
	}

	public void Update()
	{
	}

	public void Start()
	{
		Object.Instantiate(transform.gameObject);
	}

	public bool CLGEJJGPNEH(BoxCollider KILFPECINGN, BoxCollider NGKEKJONDPN)
	{
		bool flag = false;
		bool flag2 = false;
		float num = Mathf.Abs(KILFPECINGN.center.x - NGKEKJONDPN.center.x);
		float num2 = Mathf.Abs(KILFPECINGN.center.y - NGKEKJONDPN.center.y);
		float num3 = Mathf.Abs(KILFPECINGN.center.z - NGKEKJONDPN.center.z);
		if ((double)num < 0.1 && (double)num2 < 0.1 && (double)num3 < 0.1)
		{
			flag = true;
		}
		float num4 = Mathf.Abs(KILFPECINGN.size.x - NGKEKJONDPN.size.x);
		float num5 = Mathf.Abs(KILFPECINGN.size.y - NGKEKJONDPN.size.y);
		float num6 = Mathf.Abs(KILFPECINGN.size.z - NGKEKJONDPN.size.z);
		if ((double)num4 < 0.1 && (double)num5 < 0.1 && (double)num6 < 0.1)
		{
			flag2 = true;
		}
		if (flag & flag2)
		{
			return true;
		}
		return false;
	}
}
