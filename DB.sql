CREATE TABLE [dbo].[is_library_category](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[category_name] [nvarchar](255) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO




CREATE TABLE [dbo].[is_library_books](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[title] [nvarchar](255) NOT NULL,
	[description] [nvarchar](max) NULL,
	[author] [nvarchar](100) NOT NULL,
	[category] [int] NOT NULL,
	[create_by] [varchar](20) NULL,
	[create_at] [datetime] NULL,
	[update_by] [varchar](20) NULL,
	[update_at] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

ALTER TABLE [dbo].[is_library_books] ADD  DEFAULT (getdate()) FOR [create_at]
GO

ALTER TABLE [dbo].[is_library_books] ADD  DEFAULT (getdate()) FOR [update_at]
GO

ALTER TABLE [dbo].[is_library_books]  WITH CHECK ADD FOREIGN KEY([category])
REFERENCES [dbo].[is_library_category] ([id])
GO
