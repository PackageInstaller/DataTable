namespace VGame.ModelView
{
	public static class StageAudioTable
	{
		public static CCharacterDetailAudio Find(IPCharacterEnum ip, string cam)
		{
			int num = 2;
			object obj3 = default;
			object obj = default;
			Tables tables = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(cam))
					{
						return null;
					}
					num = 6;
					break;
				case 4:
				{
					object obj4 = obj3;
					if (obj4 == null)
					{
						obj = obj4;
						num = 1;
					}
					else
					{
						obj = obj4;
						num = 0;
					}
					break;
				}
				case 1:
					return null;
				case 6:
				{
					Tables tables2 = CfgManager.tables;
					if (tables2 == null)
					{
						tables = tables2;
						num = 5;
					}
					else
					{
						tables = tables2;
						num = 3;
					}
					break;
				}
				case 5:
					obj2 = null;
					goto IL_0083;
				case 3:
					obj2 = ((Tables)(tables)).TbCharacterDetailAudio;
					goto IL_0083;
				case 0:
					{
						return ((TbCharacterDetailAudio)(obj)).Get((IPCharacterEnum)((int)ip), (string)(cam));
					}
					IL_0083:
					obj3 = obj2;
					num = 4;
					break;
				}
			}
		}
	}
}
