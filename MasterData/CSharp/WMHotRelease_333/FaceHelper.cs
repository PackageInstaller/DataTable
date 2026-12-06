using System.Collections.Generic;
using UnityEngine;

public static class FaceHelper
{
	public static Face GetVirtualFaceTo(BaseUnitCtrl target, BaseUnitCtrl self)
	{
		switch (GetVirtualFaceToInFiveDirection(target, self))
		{
		case FaceInFive.Front:
		case FaceInFive.FrontSide:
			return Face.Front;
		case FaceInFive.BehindSide:
		case FaceInFive.Side:
			return Face.Side;
		default:
			return Face.Behind;
		}
	}

	public static FaceInFive GetVirtualFaceToInFiveDirection(BaseUnitCtrl target, BaseUnitCtrl self)
	{
		List<GridVector> occupyGrids = target.model.GetOccupyGrids();
		FaceToP virtualFaceToP = GetVirtualFaceToP(occupyGrids, self.model.pos);
		FaceInFive faceInFive = ReturnFace(virtualFaceToP);
		FaceTo virtualFaceTo = target.view.GetVirtualFaceTo();
		if (virtualFaceTo == FaceTo.Left)
		{
			return faceInFive;
		}
		int num = (int)faceInFive;
		switch (num)
		{
		case 0:
		case 1:
			return (FaceInFive)(num + 2);
		case 2:
		case 3:
			return (FaceInFive)(num - 2);
		default:
			return (FaceInFive)num;
		}
	}

	private static FaceToP GetVirtualFaceToP(List<GridVector> gridVectors, GridVector modelPos)
	{
		List<FaceToP> list = new List<FaceToP>();
		for (int i = 0; i < gridVectors.Count; i++)
		{
			list.Add(GetVirtualFaceToP(gridVectors.get_Item(i), modelPos));
		}
		if (list.Count == 1)
		{
			return list.get_Item(0);
		}
		return GetFaceToPForGridVectors(list);
	}

	private static FaceToP GetFaceToPForGridVectors(List<FaceToP> faceToPs)
	{
		List<FaceToP> list = new List<FaceToP>();
		list.Add(FaceToP.Left);
		list.Add(FaceToP.Down);
		list.Add(FaceToP.Right);
		list.Add(FaceToP.Up);
		List<FaceToP> list2 = list;
		for (int i = 0; i < list2.Count; i++)
		{
			if (faceToPs.Contains(list2.get_Item(i)))
			{
				return list2.get_Item(i);
			}
		}
		return faceToPs.get_Item(0);
	}

	private static FaceToP GetVirtualFaceToP(GridVector targetPos, GridVector modelPos)
	{
		if (modelPos.x < targetPos.x)
		{
			if (modelPos.y < targetPos.y)
			{
				return FaceToP.LeftDown;
			}
			if (modelPos.y == targetPos.y)
			{
				return FaceToP.Left;
			}
			if (modelPos.y > targetPos.y)
			{
				return FaceToP.LeftUp;
			}
		}
		else if (modelPos.x > targetPos.x)
		{
			if (modelPos.y < targetPos.y)
			{
				return FaceToP.RightDown;
			}
			if (modelPos.y == targetPos.y)
			{
				return FaceToP.Right;
			}
			if (modelPos.y > targetPos.y)
			{
				return FaceToP.RightUp;
			}
		}
		else if (modelPos.x == targetPos.x)
		{
			if (modelPos.y < targetPos.y)
			{
				return FaceToP.Down;
			}
			if (modelPos.y > targetPos.y)
			{
				return FaceToP.Up;
			}
		}
		Debug.LogError("返回方位错误");
		return FaceToP.None;
	}

	private static FaceInFive ReturnFace(FaceToP faceToP)
	{
		switch (faceToP)
		{
		case FaceToP.Left:
			return FaceInFive.Front;
		case FaceToP.LeftDown:
		case FaceToP.LeftUp:
			return FaceInFive.FrontSide;
		case FaceToP.Right:
			return FaceInFive.Behind;
		case FaceToP.RightDown:
		case FaceToP.RightUp:
			return FaceInFive.BehindSide;
		default:
			return FaceInFive.Side;
		}
	}
}
