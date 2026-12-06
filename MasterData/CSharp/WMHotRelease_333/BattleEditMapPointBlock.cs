using UnityEngine;

public class BattleEditMapPointBlock : IBattleEditDragElement
{
	public GameObject gameObject { get; private set; }

	public MapPointBlockData data { get; private set; }

	public BattleEditMapPointBlock(MapPointBlockData data)
	{
		this.data = data;
		Refresh();
	}

	public void Refresh()
	{
		if (gameObject != null)
		{
			DestroySelf();
		}
		gameObject = CreateBlock(data);
		if (gameObject != null)
		{
			MapGridLayout.inst.RecordRenderer(gameObject.GetComponentsInChildren<Renderer>());
		}
	}

	public void DestroySelf()
	{
		Object.DestroyImmediate(gameObject);
	}

	public GameObject CreateBlock(MapPointBlockData data)
	{
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(data.pos);
		if (byPos == null)
		{
			Debug.LogWarning("创建额外的地格与装饰物为null,可能母地格被删了了.? :" + data.pos);
			return null;
		}
		Vector3 worldPos = MapGridLayout.inst.ToWorldPos(data.pos);
		worldPos.y += byPos.height + 0.01f;
		worldPos += data.position;
		return CreateBlock(data, worldPos);
	}

	public static GameObject CreateBlock(MapPointBlockData data, Vector3 worldPos)
	{
		string path = data.path;
		GameObject gameObject = WMResources.Load<GameObject>(path);
		if (gameObject == null)
		{
			Debug.LogWarning("物料不存在:" + path);
			return null;
		}
		GameObject gameObject2 = Object.Instantiate(gameObject);
		gameObject2.transform.parent = MapGridLayout.inst.gameObject.transform;
		Vector3 one = Vector3.one;
		if (data.isMirror)
		{
			one.x *= -1f;
		}
		gameObject2.transform.localScale = one;
		gameObject2.transform.position = worldPos;
		if (data.isRandomRotation)
		{
			gameObject2.transform.localEulerAngles = new Vector3(data.is2D ? 60 : 0, Random.Range(0f, 360f), 0f);
		}
		else
		{
			gameObject2.transform.localEulerAngles = new Vector3(data.is2D ? 60 : 0, (float)(data.yRotate * 90) + float.Parse(data.yRotateOffset), 0f);
		}
		gameObject2.name = gameObject2.name.Replace("(Clone)", string.Empty);
		return gameObject2;
	}

	public EditDragType GetDragType()
	{
		return EditDragType.block;
	}
}
