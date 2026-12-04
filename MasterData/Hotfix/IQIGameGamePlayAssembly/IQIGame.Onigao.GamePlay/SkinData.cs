using CfgTable;
using IQIGame.Onigao.Framework;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class SkinData : IReusableClass
{
	public int cid { get; private set; }

	public int expireTime { get; private set; }

	public bool isNew { get; private set; }

	public CfgSkin cfgSkin => TableCenter.skin.Get(cid);

	public uint MaxStore => 200u;

	public void Update(SkinPOD pod)
	{
		Update(pod.cid, pod.expireTime, pod.isNew);
	}

	public void Update(int cid, int expireTime = -1, bool isNew = false)
	{
		this.cid = cid;
		this.expireTime = expireTime;
		this.isNew = isNew;
	}

	public void OnReset()
	{
		cid = 0;
		expireTime = 0;
		isNew = false;
	}
}
