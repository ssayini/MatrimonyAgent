
INSERT INTO Documents (FileName, ContentType, PdfData)
SELECT
  'finra.pdf',
  'application/pdf',
  BulkColumn
FROM OPENROWSET(BULK 'C:\Documents\finra.pdf', SINGLE_BLOB) AS x;

