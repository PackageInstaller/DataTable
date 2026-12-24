namespace VGame.Model.Mail
{
	public class MailData
	{
		public MailAttachment Attachment;

		public MailAttachment ShowAttachment;

		public ulong MailId { get; set; }

		public int Type { get; set; }

		public string Title { get; set; }

		public string Content { get; set; }

		public List<int> ContentTextIds { get; set; } = new List<int>();

		public long SendTime { get; set; }

		public string Src { get; set; }

		public string IconPath { get; set; }

		public int ReadStatus { get; set; }

		public int RecvStatus { get; set; }

		public int IsCollected { get; set; }

		public bool HasClaimableAttachment()
		{
			int num = 0;
			MailAttachment mailAttachment2 = default;
			object obj2 = default;
			MailAttachment mailAttachment = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
				{
					MailAttachment attachment2 = Attachment;
					if (attachment2 == null)
					{
						mailAttachment2 = attachment2;
						num = 3;
					}
					else
					{
						mailAttachment2 = attachment2;
						num = 5;
					}
					break;
				}
				case 6:
					num = ((obj2 != null) ? 4 : 2);
					break;
				case 4:
				{
					MailAttachment attachment = Attachment;
					if (attachment == null)
					{
						mailAttachment = attachment;
						num = 7;
					}
					else
					{
						mailAttachment = attachment;
						num = 1;
					}
					break;
				}
				case 5:
					obj = mailAttachment2.Items;
					goto IL_00b0;
				case 1:
					return (uint)mailAttachment.Items.Count > (uint)(0);
				case 3:
					obj = null;
					goto IL_00b0;
				case 7:
					return (byte)(1) != 0;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_00b0:
					obj2 = obj;
					num = 6;
					break;
				}
			}
		}

		public List<ItemData> GetVisibleAwardItems()
		{
			int num = 3;
			MailAttachment mailAttachment2 = default;
			MailAttachment mailAttachment = default;
			while (true)
			{
				switch (num)
				{
				case 6:
				{
					MailAttachment attachment = Attachment;
					if (attachment == null)
					{
						mailAttachment2 = attachment;
						num = 2;
					}
					else
					{
						mailAttachment2 = attachment;
						num = 0;
					}
					break;
				}
				case 0:
					return mailAttachment2.Items;
				default:
					num = ((((MailData)(this)).RecvStatus != 0) ? 4 : 6);
					break;
				case 2:
					return null;
				case 4:
				{
					MailAttachment showAttachment = ShowAttachment;
					if (showAttachment == null)
					{
						mailAttachment = showAttachment;
						num = 5;
					}
					else
					{
						mailAttachment = showAttachment;
						num = 1;
					}
					break;
				}
				case 5:
					return null;
				case 1:
					return mailAttachment.Items;
				}
			}
		}
	}
}
