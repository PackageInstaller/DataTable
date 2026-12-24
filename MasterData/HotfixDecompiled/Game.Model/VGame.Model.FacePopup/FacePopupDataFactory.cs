namespace VGame.Model.FacePopup
{
	public static class FacePopupDataFactory
	{
		public static object Create(FacePhoto config, int themeIndex = 1, int totalInTheme = 1)
		{
			int num = ((config != null) ? 7 : 5);
			int num2 = default;
			object obj = default;
			ActivityPopupData activityPopupData = default;
			OperationPopupData operationPopupData = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 = ((FacePhoto)(config)).Type;
					num = ((num2 == 2) ? 2 : 6);
					continue;
				case 6:
					if (num2 != 3)
					{
						obj = null;
						goto IL_0157;
					}
					num = 0;
					continue;
				case 1:
					((ActivityPopupData)(activityPopupData)).ParseFromConfig((FacePhoto)(config), (themeIndex), (totalInTheme));
					break;
				case 0:
					obj = new ActivityPopupData();
					goto IL_0157;
				default:
					Log.LogError((string)("[FacePopupDataFactory] 配置表数据为 null"));
					return null;
				case 4:
					Log.LogError((string)("[FacePopupDataFactory] 未支持的拍脸图类型: {0}"), (((FacePhoto)(config)).Type));
					return null;
				case 8:
					((OperationPopupData)(operationPopupData)).ParseFromConfig((FacePhoto)(config), (themeIndex), (totalInTheme));
					break;
				case 9:
					activityPopupData = obj as ActivityPopupData;
					if (activityPopupData != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					operationPopupData = obj as OperationPopupData;
					num = ((operationPopupData == null) ? 9 : 8);
					continue;
				case 2:
					{
						obj = new OperationPopupData();
						goto IL_0157;
					}
					IL_0157:
					num = ((obj != null) ? 3 : 4);
					continue;
				}
				break;
			}
			return obj;
		}
	}
}
