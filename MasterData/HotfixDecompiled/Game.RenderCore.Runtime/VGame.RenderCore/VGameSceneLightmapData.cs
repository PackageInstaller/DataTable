namespace VGame.RenderCore
{
	[Serializable]
	public class VGameSceneLightmapData
	{
		[SerializeField]
		internal Texture2D[] LightmapColor;

		[SerializeField]
		internal Texture2D[] LightmapDir;

		[SerializeField]
		internal Texture2D[] ShadowMask;

		[SerializeField]
		private VGameObjectLightmapData[] _objLightmapDatas;

		[SerializeField]
		private VGameObjectLightmapData[] _terrainLightmapDatas;

		internal ReadOnlySpan<VGameObjectLightmapData> GetObjectLightmapDatas()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return null;
				case 2:
					return _objLightmapDatas.AsSpan();
				}
				num = ((_objLightmapDatas == null) ? 0 : 2);
			}
		}

		internal ReadOnlySpan<VGameObjectLightmapData> GetTerrainLightmapDatas()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return null;
				case 1:
					return _terrainLightmapDatas.AsSpan();
				}
				num = ((_terrainLightmapDatas != null) ? 1 : 0);
			}
		}

		public void CopyFrom(VGameSceneLightmapData data)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_85_default;
			__obf_state_85_9:
				if (num3 >= _objLightmapDatas.Length)
				{
					goto IL_010f;
				}
				goto __obf_state_85_2;
			__obf_state_85_0:
				if (num2 >= _terrainLightmapDatas.Length)
				{
					return;
				}
				goto __obf_state_85_4;
			__obf_state_85_2:
				_objLightmapDatas[num3] = data._objLightmapDatas[num3];
				num3 += 1;
				goto IL_0104;
			__obf_state_85_4:
				_terrainLightmapDatas[num2] = data._terrainLightmapDatas[num2];
				num2 += 1;
				goto IL_00f9;
			__obf_state_85_3:
				if (data._objLightmapDatas.Length != 0)
				{
					goto __obf_state_85_7;
				}
				goto IL_010f;
			__obf_state_85_6:
				if (data._terrainLightmapDatas != null)
				{
					goto __obf_state_85_10;
				}
				goto IL_0070;
			__obf_state_85_10:
				if (data._terrainLightmapDatas.Length != 0)
				{
					goto __obf_state_85_5;
				}
				goto IL_0070;
			__obf_state_85_7:
				_objLightmapDatas = new VGameObjectLightmapData[data._objLightmapDatas.Length];
				num3 = 0;
				goto IL_0104;
			__obf_state_85_5:
				_terrainLightmapDatas = new VGameObjectLightmapData[data._terrainLightmapDatas.Length];
				num2 = 0;
				goto IL_00f9;
			__obf_state_85_default:
				LightmapColor = data.LightmapColor;
				LightmapDir = data.LightmapDir;
				ShadowMask = data.ShadowMask;
				if (data._objLightmapDatas != null)
				{
					goto __obf_state_85_3;
				}
				goto IL_010f;
			__obf_state_85_1:
				{
					_terrainLightmapDatas = null;
					return;
				}
			IL_0104:
				goto __obf_state_85_9;
			IL_010f:
				goto __obf_state_85_6;
			IL_0070:
				goto __obf_state_85_1;
			IL_00f9:
				goto __obf_state_85_0;


		}
	}
}
