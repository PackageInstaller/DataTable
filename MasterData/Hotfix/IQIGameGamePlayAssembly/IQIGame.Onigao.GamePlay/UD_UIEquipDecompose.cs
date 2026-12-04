using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_UIEquipDecompose : UIBaseData
{
	public List<long> idList;

	public static UD_UIEquipDecompose Create()
	{
		UD_UIEquipDecompose uD_UIEquipDecompose = ClassPool<UD_UIEquipDecompose>.Get();
		uD_UIEquipDecompose.idList = ListPool<long>.Get();
		return uD_UIEquipDecompose;
	}

	public UD_UIEquipDecompose AddRange(IEnumerable<long> collection)
	{
		idList.AddRange(collection);
		return this;
	}

	public override void OnPoolReset()
	{
		ListPool<long>.Put(idList);
		idList = null;
	}
}
