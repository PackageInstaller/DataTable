namespace VGame.Function.Mail
{
	public static class MailDataConverter
	{
		public static List<MailData> FromNotify(MailInfoListMsg message, int mailType)
		{
			int num = 0;
			List<MailData> list = default;
			MailInfoMsg current = default;
			MailData mailData4 = default;
			MailData mailData2 = default;
			int num3 = default;
			MailData mailData6 = default;
			MailData mailData7 = default;
			while (true)
			{
				switch (num)
				{
				default:
					list = new List<MailData>();
					if (message != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					if (((MailInfoListMsg)(message)).MailList != null)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					if (((MailInfoListMsg)(message)).MailList != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
				{
					using (IEnumerator<MailInfoMsg> enumerator = ((MailInfoListMsg)(message)).MailList.GetEnumerator())
					{
						while (true)
						{
							IL_0238:
							num = 1;
							while (true)
							{
								MailData mailData;
								MailData mailData3;
								int num2;
								switch (num)
								{
								case 3:
									goto IL_00ad;
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0090;
									}
									num = 4;
									continue;
								default:
								{
									current = enumerator.Current;
									MailData mailData5 = new MailData();
									((MailData)(mailData5)).MailId = (((MailInfoMsg)(current)).MailId);
									((MailData)(mailData5)).Type = (mailType);
									((MailData)(mailData5)).Title = (string)(((MailInfoMsg)(current)).Title);
									((MailData)(mailData5)).Content = (string)(((MailInfoMsg)(current)).Content);
									((MailData)(mailData5)).ContentTextIds = (List<int>)(MailDataConverter.CopyContentTextIds((IList<int>)(((MailInfoMsg)(current)).ContentTextids)));
									((MailData)(mailData5)).SendTime = (((MailInfoMsg)(current)).SendTime);
									((MailData)(mailData5)).Src = (string)(((MailSrcMsg)(((MailInfoMsg)(current)).Src)).Name.ToString());
									((MailData)(mailData5)).ReadStatus = (((MailInfoMsg)(current)).ReadStatus);
									((MailData)(mailData5)).RecvStatus = (((MailInfoMsg)(current)).RecvStatus);
									if (mailType != 2)
									{
										mailData4 = mailData5;
										mailData2 = mailData5;
										num = 2;
									}
									else
									{
										mailData4 = mailData5;
										mailData2 = mailData5;
										num = 0;
									}
									continue;
								}
								case 0:
									mailData = mailData2;
									mailData3 = mailData4;
									num2 = ExprUtility.Xor((-2097817526), (-2097817525));
									break;
								case 2:
									mailData = mailData2;
									mailData3 = mailData4;
									num2 = ((MailInfoMsg)(current)).Star;
									break;
								}
								num3 = num2;
								mailData6 = mailData3;
								mailData7 = mailData;
								num = 3;
								continue;
								IL_00ad:
								MailData mailData8 = mailData7;
								((MailData)(mailData6)).IsCollected = (num3);
								mailData8.Attachment = MailDataConverter.GetMailAttachmentFromServer((MailAttachmentMsg)(((MailInfoMsg)(current)).Attachment));
								mailData8.ShowAttachment = MailDataConverter.GetMailAttachmentFromServer((MailAttachmentMsg)(((MailInfoMsg)(current)).ShowAttachment));
								MailData item = mailData8;
								list.Add(item);
								goto IL_0238;
								continue;
								end_IL_0090:
								break;
							}
							break;
						}
					}
					break;
				}
				}
				break;
			}
			return list;
		}

		private static MailAttachment GetMailAttachmentFromServer(MailAttachmentMsg info)
		{
			int num;
			if (info != null)
			{
				num = 0;
				goto IL_0008;
			}
			object obj = null;
			goto IL_0048;
			IL_0008:
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (obj2 != null)
					{
						goto IL_0021;
					}
					return null;
				case 2:
					return new MailAttachment
					{
						Items = ServerDataConverter.ToList((IEnumerable<ItemMsg>)(((MailAttachmentMsg)(info)).ItemList), (Func<ItemMsg, ItemData>)(new Func<ItemMsg, ItemData>(ServerDataConverter.GetItemData)))
					};
				}
				break;
				IL_0021:
				num = 2;
			}
			obj = ((MailAttachmentMsg)(info)).ItemList;
			goto IL_0048;
			IL_0048:
			obj2 = obj;
			num = 1;
			goto IL_0008;
		}

		private static List<int> CopyContentTextIds(IList<int> textIds)
		{
			if (textIds != null)
			{
				int num = 0;
				List<int> list = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						list = new List<int>(textIds.Count);
						num2 = 0;
						goto IL_0020;
					case 3:
						list.Add(textIds[num2]);
						num2 = ExprUtility.Add((num2), (1));
						goto IL_0020;
					case 1:
						{
							if (num2 < textIds.Count)
							{
								num = 3;
								continue;
							}
							return list;
						}
						IL_0020:
						num = 1;
						continue;
					}
					if (textIds.Count != 0)
					{
						num = 2;
						continue;
					}
					break;
				}
			}
			return new List<int>();
		}
	}
}
