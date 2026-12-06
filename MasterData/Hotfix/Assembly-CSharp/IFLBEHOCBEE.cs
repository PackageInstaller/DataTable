using UnityEngine;

public struct IFLBEHOCBEE : BLLPIEFJJOM
{
	private bool CFACBHFGIJJ;

	public string PHBNODPGHBA;

	public int OEHICKCCLDK;

	public bool JAEPLCJNPDA;

	public static IFLBEHOCBEE BAIANJDKAJL(string PHBNODPGHBA, int MOOIAKONNFG)
	{
		return new IFLBEHOCBEE
		{
			CFACBHFGIJJ = true,
			OEHICKCCLDK = MOOIAKONNFG,
			PHBNODPGHBA = PHBNODPGHBA,
			JAEPLCJNPDA = true
		};
	}

	public void OHCJEIBOILH(Transform OFMMBJAKPIN)
	{
		Transform transform = OFMMBJAKPIN.Find(PHBNODPGHBA);
		if (null == transform)
		{
			return;
		}
		Collider[] componentsInChildren = transform.gameObject.GetComponentsInChildren<Collider>();
		if (componentsInChildren != null)
		{
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].isTrigger = JAEPLCJNPDA;
				componentsInChildren[i].gameObject.layer = OEHICKCCLDK;
			}
		}
	}

	public static IFLBEHOCBEE BAPBKKBJAFB(string PHBNODPGHBA, int MOOIAKONNFG)
	{
		return new IFLBEHOCBEE
		{
			CFACBHFGIJJ = true,
			OEHICKCCLDK = MOOIAKONNFG,
			PHBNODPGHBA = PHBNODPGHBA,
			JAEPLCJNPDA = false
		};
	}

	public bool AFFJPPPMDLD()
	{
		return CFACBHFGIJJ;
	}
}
