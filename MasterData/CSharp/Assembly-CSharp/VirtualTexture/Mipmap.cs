using System.Text;
using Unity.Collections;

namespace VirtualTexture;

public class Mipmap
{
	public int size;

	public byte mipLevel;

	public int virtualWidth;

	public int pageCount;

	public int pageDataOffset;

	public Mipmap(uint layerIndex, byte mipLevel, int mip0ITSize, int pageSize)
	{
		this.mipLevel = mipLevel;
		size = mip0ITSize >> (int)mipLevel;
		virtualWidth = pageSize << (int)mipLevel;
		pageCount = size * size;
	}

	private void LogMortonCode(int size)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine($"Morton: {size}");
		for (int num = size - 1; num >= 0; num--)
		{
			stringBuilder.Append(num + ": \t");
			for (int i = 0; i < size; i++)
			{
				uint num2 = MortonCode.Encode((uint)i, (uint)num);
				stringBuilder.Append($"{num2}\t");
			}
			stringBuilder.AppendLine();
		}
	}

	public int GetPageIndex(int morton)
	{
		return pageDataOffset + morton;
	}

	public void BindFinalizer(VTTextureObject texObj, uint offset, VTConfigs configs)
	{
		bool value = texObj.MaxMip == mipLevel;
		int num = texObj.PageX >> (int)mipLevel;
		int num2 = texObj.PageY >> (int)mipLevel;
		int num3 = num * num2;
		int texObjIndex = configs.Data.AddTexObj(texObj);
		for (int i = 0; i < num3; i++)
		{
			int num4 = i + (int)offset;
			int num5 = pageDataOffset + num4;
			MortonCode.Decode((uint)i, out var x, out var y);
			if (configs.Data.GetPageData(num5).tileIndex >= 0)
			{
				VTPhysicalTable.PageTileBinder.Unbind(num5, configs.Data.GetTileDataArray(), configs.Data.GetPageDataArray());
			}
			configs.Data.SetPageTexObjInfo(num5, texObjIndex, (int)x, (int)y);
			configs.Data.SetPageAlwaysInCache(num5, value);
			configs.Data.SetPageLoadFlag(num5, LoadFlag.FLAG_NONE);
		}
	}

	public void UnbindFinalizer(VTTextureObject texObj, uint offset, VTPhysicalTable _physicalTable, VTConfigs configs)
	{
		int num = texObj.PageX >> (int)mipLevel;
		int num2 = texObj.PageY >> (int)mipLevel;
		int num3 = num * num2;
		NativeArray<TileData> tileDataArray = configs.Data.GetTileDataArray();
		int texObjIndex = texObj.TexObjIndex;
		configs.Data.RemoveTexObj(texObjIndex);
		for (int i = 0; i < num3; i++)
		{
			int num4 = i + (int)offset;
			int num5 = pageDataOffset + num4;
			VTPageData pageData = configs.Data.GetPageData(num5);
			int tileIndex = pageData.tileIndex;
			VTTextureObject texObj2 = configs.Data.GetTexObj(pageData.texObjIndex);
			if (texObj2 != null && texObj2.Finalizer != null)
			{
				texObj2.Finalizer.Cancel(num5);
			}
			VTPhysicalTable.PageTileBinder.Unbind(num5, tileDataArray, configs.Data.GetPageDataArray());
			configs.Data.SetPageTexObjInfo(num5, -1, int.MaxValue, int.MaxValue);
			configs.Data.SetPageLoadFlag(num5, LoadFlag.FLAG_IGNORE);
			if (tileIndex >= 0)
			{
				_physicalTable.MoveToFront(tileIndex);
			}
		}
	}
}
