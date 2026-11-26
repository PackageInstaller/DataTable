using UnityEngine;

namespace VirtualTexture;

public class PageGobjData
{
	public PageGobjData Parent;

	public GameObject Gobj;

	public Transform Node;

	public int Counter = 1;

	public string Prefix = "";

	public void MakeGobj(Transform parent, int pageIndex, VTConfigs configs, VTPhysicalTable physicalTable)
	{
		VTPageData pageData = configs.Data.GetPageData(pageIndex);
		VTTextureObject texObj = configs.Data.GetTexObj(pageData.texObjIndex);
		if (texObj != null && texObj.TryGetRenderConfigs(EVTRenderUsage.PageTexture, out var configs2))
		{
			Vector4 vector = configs2.Block.GetVector("_LocalBounds");
			float z = vector.z;
			float w = vector.w;
			float x = vector.x;
			float y = vector.y;
			float num = texObj.PageX >> (int)pageData.mip;
			float num2 = 1f / num;
			float num3 = ((float)pageData.otCoordX + 0.5f) * num2;
			float num4 = ((float)pageData.otCoordY + 0.5f) * num2;
			Vector3 position = default;
			position.x = num3 * x + z;
			position.y = 0f;
			position.z = num4 * y + w;
			Vector3 lossyScale = parent.lossyScale;
			Vector3 localScale = default;
			localScale.x = num2 * x / lossyScale.x;
			localScale.z = num2 * y / lossyScale.z;
			localScale.y = 10f / lossyScale.y;
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
			gameObject.GetComponent<Collider>().enabled = false;
			TileData tileData = physicalTable.GetTileData(pageData.tileIndex);
			Prefix = pageData.mip + ", " + pageData.mortonID + ", " + tileData.lastFrame;
			gameObject.name = Prefix;
			gameObject.transform.SetParent(parent);
			gameObject.transform.position = position;
			gameObject.transform.localScale = localScale;
			Gobj = gameObject;
			Node = gameObject.transform;
		}
	}

	public PageGobjData AddChild(int pageIndex, VTConfigs configs, VTPhysicalTable physicalTable)
	{
		VTPageData pageData = configs.Data.GetPageData(pageIndex);
		VTTextureObject texObj = configs.Data.GetTexObj(pageData.texObjIndex);
		if (texObj == null || !texObj.TryGetRenderConfigs(EVTRenderUsage.PageTexture, out var _))
		{
			return null;
		}
		PageGobjData pageGobjData = new PageGobjData();
		pageGobjData.MakeGobj(Node, pageIndex, configs, physicalTable);
		AddChild(pageGobjData);
		return pageGobjData;
	}

	public void AddChild(PageGobjData child)
	{
		child.Parent = this;
		AddCounter(child.Counter);
	}

	public void AddCounter(int num)
	{
		Counter += num;
		Gobj.name = Prefix + " " + Counter;
		if (Parent != null)
		{
			Parent.AddCounter(num);
		}
	}
}
