using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class UD_ItemGet : UIBaseData
{
	public List<ItemShowPOD> showList = new List<ItemShowPOD>();

	public static UD_ItemGet Create(List<ItemShowPOD> podList)
	{
		UD_ItemGet uD_ItemGet = ClassPool<UD_ItemGet>.Get();
		uD_ItemGet.showList.AddRange(podList);
		return uD_ItemGet;
	}

	public override void OnPoolReset()
	{
		showList.Clear();
	}
}
