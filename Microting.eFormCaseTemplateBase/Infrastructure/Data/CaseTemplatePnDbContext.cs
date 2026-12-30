// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using Microsoft.EntityFrameworkCore;
using Microting.eForm.Dto;
using Microting.eFormApi.BasePn.Abstractions;
using Microting.eFormApi.BasePn.Infrastructure.Database.Entities;
using Microting.eFormCaseTemplateBase.Infrastructure.Data.Entities;
using Case = Microting.eFormCaseTemplateBase.Infrastructure.Data.Entities.Case;

namespace Microting.eFormCaseTemplateBase.Infrastructure.Data
{
    public class CaseTemplatePnDbContext : DbContext, IPluginDbContext
    {

        public CaseTemplatePnDbContext() { }

        public CaseTemplatePnDbContext(DbContextOptions<CaseTemplatePnDbContext> options)
            : base(options)
        {
        }

        public DbSet<Case> Cases { get; set; }
        public DbSet<CaseVersion> CaseVersions { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<DocumentVersion> DocumentVersions { get; set; }
        public DbSet<DocumentSite> DocumentSites { get; set; }
        public DbSet<DocumentSiteVersion> DocumentSiteVersions { get; set; }
        public DbSet<DocumentSiteTag> DocumentSiteTags { get; set; }
        public DbSet<DocumentSiteTagVersion> DocumentSiteTagVersions { get; set; }
        public DbSet<Folder> Folders { get; set; }
        public DbSet<FolderVersion> FolderVersions { get; set; }
        public DbSet<FolderTranslation> FolderTranslations { get; set; }
        public DbSet<FolderTranslationVersion> FolderTranslationVersions { get; set; }
        public DbSet<FolderProperty> FolderProperties { get; set; }
        public DbSet<FolderPropertyVersion> FolderPropertyVersions { get; set; }
        public DbSet<DocumentUploadedData> DocumentUploadedDatas { get; set; }
        public DbSet<DocumentUploadedDataVersion> DocumentUploadedDataVersions { get; set; }
        public DbSet<DocumentTranslation> DocumentTranslations { get; set; }
        public DbSet<DocumentTranslationVersion> DocumentTranslationVersions { get; set; }
        public DbSet<DocumentProperty> DocumentProperties { get; set; }
        public DbSet<DocumentPropertyVersion> DocumentPropertyVersions { get; set; }

        // plugin settings
        public DbSet<PluginConfigurationValue> PluginConfigurationValues { get; set; }
        public DbSet<PluginConfigurationValueVersion> PluginConfigurationValueVersions { get; set; }
        public DbSet<PluginPermission> PluginPermissions { get; set; }
        public DbSet<PluginGroupPermission> PluginGroupPermissions { get; set; }
        public DbSet<PluginGroupPermissionVersion> PluginGroupPermissionVersions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}