using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_ItemUse : UIBaseData
{
	public virtual string strTitle { get; set; } = "";

	public virtual long itemSid { get; set; }

	public virtual int itemCid { get; set; }

	public virtual int cntOnceChange { get; set; } = 1;

	public CfgItem cfgData => TableCenter.item.Get(itemCid);

	public UD_ItemUse Sync(string strTitle, long itemSid, int itemCid, int cntOnceChange = 1)
	{
		this.strTitle = strTitle;
		this.itemSid = itemSid;
		this.itemCid = itemCid;
		this.cntOnceChange = cntOnceChange;
		return this;
	}

	public void Clear()
	{
		strTitle = "";
		itemSid = 0L;
		itemCid = 0;
		cntOnceChange = 1;
	}

	public override void OnPoolReset()
	{
		Clear();
	}

	public static UD_ItemUse NewFromPool()
	{
		return ClassPool.Get<UD_ItemUse>();
	}
}
