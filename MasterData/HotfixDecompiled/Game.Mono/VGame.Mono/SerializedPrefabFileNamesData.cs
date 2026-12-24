namespace VGame.Mono
{
	public class SerializedPrefabFileNamesData : ScriptableObject
	{
		public List<string> FileAdress = new List<string>();

		public List<string> FileNames = new List<string>();

		public List<SerializedPrefabFileInfo> FileInfos = new List<SerializedPrefabFileInfo>();

		public List<ComponentMask> ComponentMasks = new List<ComponentMask>();

		public List<int> ComponentMasksCount = new List<int>();

		public void AddFileInfo(short fileIndex, int length, long fileOffset)
		{
			SerializedPrefabFileInfo item = new SerializedPrefabFileInfo
			{
				FileIndex = fileIndex,
				Length = length,
				FileOffset = fileOffset
			};
			FileInfos.Add(item);
		}
	}
}
