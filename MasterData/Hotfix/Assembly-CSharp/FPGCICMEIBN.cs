public struct FPGCICMEIBN
{
	public string MOLMKCBPIAH;

	public float BPOANGDNLAK;

	public long BDAJMKAMBDL;

	public int DEHMKFFNMPP;

	public override string ToString()
	{
		long num = ((BDAJMKAMBDL < 0) ? 0 : BDAJMKAMBDL);
		string text = "B";
		if ((float)num > 1000f)
		{
			num /= 1000;
			text = "KB";
			if ((float)num > 1000f)
			{
				num /= 1000;
				text = "MB";
			}
		}
		return $"监控名称：{MOLMKCBPIAH}    消耗时间：{BPOANGDNLAK}秒    产生的堆内存垃圾：{num}{text}    触发GC次数：{DEHMKFFNMPP}";
	}
}
